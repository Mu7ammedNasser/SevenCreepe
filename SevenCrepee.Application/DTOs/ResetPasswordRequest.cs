namespace SevenCrepee.Application.DTOs
{
    public record ResetPasswordRequest(string Email, string Code, string NewPassword);
}
