using System.Text.Json.Serialization;

namespace SevenCrepee.Application.DTOs
{
    public record ResetPasswordRequest(
        string Email,
        string? Token,
        string NewPassword,
        string? ConfirmPassword = null,
        string? Code = null)
    {
        [JsonIgnore]
        public string EffectiveToken => !string.IsNullOrWhiteSpace(Token) ? Token : (Code ?? string.Empty);
    }
}
