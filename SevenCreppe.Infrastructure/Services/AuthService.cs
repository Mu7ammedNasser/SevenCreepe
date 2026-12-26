using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SevenCrepee.Application;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.Constants;
using SevenCrepee.Application.DTOs;
using System.Net;
using System.Text;

namespace SevenCreppe.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtProvider _jwtProvider;
        private readonly IValidator<ConfirmEmailDto> _confirmEmailValidator;
        private readonly IValidator<LoginRequest> _loginValidator;
        private readonly IValidator<RegisterRequest> _registerValidator;
        private readonly IValidator<ForgetPasswordRequest> _forgetPasswordValidator;
        private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtProvider jwtProvider,
            IValidator<ConfirmEmailDto> confirmEmailValidator,
            IValidator<LoginRequest> loginValidator,
            IValidator<RegisterRequest> registerValidator,
            IValidator<ForgetPasswordRequest> forgetPasswordValidator,
            IValidator<ResetPasswordRequest> resetPasswordValidator,
            IEmailSender emailSender,
            IConfiguration configuration,
            ILogger<AuthService> logger,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtProvider = jwtProvider;
            _confirmEmailValidator = confirmEmailValidator;
            _loginValidator = loginValidator;
            _registerValidator = registerValidator;
            _forgetPasswordValidator = forgetPasswordValidator;
            _resetPasswordValidator = resetPasswordValidator;
            _emailSender = emailSender;
            _configuration = configuration;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<GeneralResult> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto)
        {
            var validationResult = await _confirmEmailValidator.ValidateAsync(confirmEmailDto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult.ValidationFailure(errors);
            }

            var user = await _userManager.FindByIdAsync(confirmEmailDto.UserId);
            if (user == null)
            {
                return GeneralResult.NotFound("User not found.");
            }

            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(confirmEmailDto.Token));
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
            if (result.Succeeded)
            {
                return GeneralResult.Success("Email confirmed successfully.");
            }

            return GeneralResult.Failure("Email confirmation failed.");
        }

        public async Task<GeneralResult<LoginResponse>> LoginAsync(LoginRequest loginRequest)
        {

            var validationResult = await _loginValidator.ValidateAsync(loginRequest);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<LoginResponse>.ValidationFailure(errors);
            }


            var user = await _userManager.FindByEmailAsync(loginRequest.Email);
            if (user is null)
                return GeneralResult<LoginResponse>.Failure("Invalid email or password.");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginRequest.Password, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                if (result.IsNotAllowed)
                    return GeneralResult<LoginResponse>.Failure("Email is not confirmed.");

                //if (result.IsLockedOut)
                //    return GeneralResult<LoginResponse>.Failure("User account is locked out.");

                return GeneralResult<LoginResponse>.Failure("Invalid email or password.");
            }

            var roles = await _userManager.GetRolesAsync(user);


            var (token, expireIn) = _jwtProvider.GenerateToken(user.Id, user.FirstName, user.LastName, user.Email!, roles);

            var response = new LoginResponse(
                Id: user.Id,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Email: user.Email!,
                Token: token,
                ExpiresIn: expireIn);

            return GeneralResult<LoginResponse>.Success(response, "Login successful.");
        }

        public async Task<GeneralResult<RegisterResponse>> RegisterAsync(RegisterRequest registerRequest)
        {
            var validationResult = await _registerValidator.ValidateAsync(registerRequest);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult<RegisterResponse>.ValidationFailure(errors);
            }

            var existingUser = await _userManager.FindByEmailAsync(registerRequest.Email);
            if (existingUser != null)
            {
                return GeneralResult<RegisterResponse>.Failure("Email is already registered.");
            }

            var user = new ApplicationUser
            {
                UserName = registerRequest.Email,
                Email = registerRequest.Email,
                FirstName = registerRequest.FirstName,
                LastName = registerRequest.LastName
            };
            var createResult = await _userManager.CreateAsync(user, registerRequest.Password);

            if (!createResult.Succeeded)
            {
                var message = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return GeneralResult<RegisterResponse>.Failure($"User registration failed: {message}");
            }

             var createRoleResult =   await _userManager.AddToRoleAsync(user, RoleConstants.Customer);

            if(!createRoleResult.Succeeded)
            {
                var message = string.Join(", ", createRoleResult.Errors.Select(e => e.Description));
                return GeneralResult<RegisterResponse>.Failure($"User registration failed: {message}");
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var baseUrl = _configuration["App:BaseUrl"];
            var confirmationLink =
                $"{baseUrl}/api/auth/confirm-email?UserId={Uri.EscapeDataString(user.Id)}&Token={Uri.EscapeDataString(token)}";


            await _emailSender.SendAsync(
                user.Email!,
                "Confirm your email",
                $"""
                <p>Hello {user.FirstName},</p>
                <p>Please confirm your email by clicking this link:</p>
                <p><a href="{confirmationLink}">Confirm Email</a></p>
                """);

            var response = new RegisterResponse(
                Id: user.Id,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Email: user.Email!
                );

            return GeneralResult<RegisterResponse>.Success(response, "User registered successfully.");



        }

        public async Task<GeneralResult> ForgetPasswordAsync(ForgetPasswordRequest forgetPasswordRequest)
        {
            const string genericSuccessMessage = "If your email is registered, you will receive a password reset link.";

            var validationResult = await _forgetPasswordValidator.ValidateAsync(forgetPasswordRequest);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult.ValidationFailure(errors);
            }

            var email = forgetPasswordRequest.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return GeneralResult.Success(genericSuccessMessage);
            }

            var rawToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(rawToken));

            var frontendBaseUrl = ResolveFrontendBaseUrl();
            var resetLink =
                $"{frontendBaseUrl}/reset-password?email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(encodedToken)}";

            _logger.LogInformation("Password reset link generated for user {UserId}.", user.Id);

            var safeFirstName = WebUtility.HtmlEncode(user.FirstName);
            var forgetPassEmailBody = $"""
                <div style="font-family: Arial, sans-serif; max-width: 560px; margin: 0 auto; color: #1f2937; line-height: 1.6;">
                    <h2 style="margin-bottom: 12px;">Reset your password</h2>
                    <p>Hello {safeFirstName},</p>
                    <p>We received a request to reset your 7Crepee account password. Click the button below to choose a new password:</p>
                    <p style="margin: 24px 0;">
                        <a href="{resetLink}" style="display: inline-block; padding: 12px 24px; background-color: #d97706; color: #ffffff; text-decoration: none; border-radius: 8px; font-weight: 600;">
                            Reset Password
                        </a>
                    </p>
                    <p style="font-size: 13px; color: #6b7280;">If the button does not work, copy and paste this link into your browser:</p>
                    <p style="font-size: 13px; word-break: break-all;"><a href="{resetLink}">{resetLink}</a></p>
                    <p style="font-size: 13px; color: #6b7280;">If you did not request a password reset, you can safely ignore this email.</p>
                </div>
                """;

            await _emailSender.SendAsync(
                user.Email!,
                "Reset your password - 7Crepee",
                forgetPassEmailBody);

            return GeneralResult.Success(genericSuccessMessage);
        }

        public async Task<GeneralResult> ResetPasswordAsync(ResetPasswordRequest resetPasswordRequest)
        {
            const string invalidOrExpiredMessage = "The password reset link is invalid or has expired. Please request a new one.";

            var validationResult = await _resetPasswordValidator.ValidateAsync(resetPasswordRequest);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.ToDictionary().ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                return GeneralResult.ValidationFailure(errors);
            }

            var email = resetPasswordRequest.Email.Trim();
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return GeneralResult.Failure(invalidOrExpiredMessage);
            }

            string decodedToken;
            try
            {
                var tokenBytes = WebEncoders.Base64UrlDecode(resetPasswordRequest.EffectiveToken.Trim());
                decodedToken = Encoding.UTF8.GetString(tokenBytes);
            }
            catch (FormatException)
            {
                _logger.LogWarning("Malformed password reset token submitted for user {UserId}.", user.Id);
                return GeneralResult.Failure(invalidOrExpiredMessage);
            }
            catch (ArgumentException)
            {
                _logger.LogWarning("Invalid password reset token submitted for user {UserId}.", user.Id);
                return GeneralResult.Failure(invalidOrExpiredMessage);
            }

            var result = await _userManager.ResetPasswordAsync(user, decodedToken, resetPasswordRequest.NewPassword);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => string.Equals(e.Code, "InvalidToken", StringComparison.OrdinalIgnoreCase)))
                {
                    _logger.LogWarning("Invalid, expired, or already-used password reset token for user {UserId}.", user.Id);
                    return GeneralResult.Failure(invalidOrExpiredMessage);
                }

                var passwordErrors = result.Errors
                    .Select(e => e.Description)
                    .Where(d => !string.IsNullOrWhiteSpace(d))
                    .ToArray();

                if (passwordErrors.Length > 0)
                {
                    return GeneralResult.ValidationFailure(
                        new Dictionary<string, string[]> { ["NewPassword"] = passwordErrors },
                        string.Join(" ", passwordErrors));
                }

                return GeneralResult.Failure(invalidOrExpiredMessage);
            }

            _logger.LogInformation("Password reset completed for user {UserId}.", user.Id);
            return GeneralResult.Success("Password has been reset successfully.");
        }

        private string ResolveFrontendBaseUrl()
        {
            var configuredFrontendUrl = _configuration["App:FrontendUrl"]?.Trim().TrimEnd('/');
            var allowedOrigins = _configuration.GetSection("App:AllowedFrontendOrigins").Get<string[]>()
                ?? Array.Empty<string>();

            var requestOrigin = _httpContextAccessor.HttpContext?.Request.Headers.Origin.FirstOrDefault()?.Trim().TrimEnd('/');
            if (!string.IsNullOrWhiteSpace(requestOrigin) &&
                Uri.TryCreate(requestOrigin, UriKind.Absolute, out _) &&
                allowedOrigins.Any(origin => string.Equals(origin?.Trim().TrimEnd('/'), requestOrigin, StringComparison.OrdinalIgnoreCase)))
            {
                return requestOrigin;
            }

            if (!string.IsNullOrWhiteSpace(configuredFrontendUrl) &&
                Uri.TryCreate(configuredFrontendUrl, UriKind.Absolute, out _))
            {
                return configuredFrontendUrl;
            }

            throw new InvalidOperationException("Frontend URL is not configured. Set App:FrontendUrl in configuration.");
        }

        public async Task ForceResetPass()
        {
            var user = await _userManager.FindByEmailAsync("abdelrahamnsaied7crepee@gmail.com");


            var token = await _userManager.GeneratePasswordResetTokenAsync(user!);

            await _userManager.ResetPasswordAsync(user!, token, "7crepeeP@a$s$ord");


        }
    }
}
