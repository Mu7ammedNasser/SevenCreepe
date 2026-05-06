using FluentValidation;
using Microsoft.AspNetCore.Identity;
using SevenCrepee.Application;
using SevenCrepee.Application.Abstraction;
using SevenCrepee.Application.DTOs;
using SevenCreppe.Infrastructure.Identity;
using System.Linq;
using System.Threading.Tasks;

namespace SevenCreppe.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IValidator<ConfirmEmailDto> _confirmEmailValidator;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            IValidator<ConfirmEmailDto> confirmEmailValidator)
        {
            _userManager = userManager;
            _confirmEmailValidator = confirmEmailValidator;
        }

        public async Task<GeneralResult> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto)
        {
            // Validation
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

            var result = await _userManager.ConfirmEmailAsync(user, confirmEmailDto.Token);
            if (result.Succeeded)
            {
                return GeneralResult.Success("Email confirmed successfully.");
            }

            return GeneralResult.Failure("Email confirmation failed.");
        }
    }
}
