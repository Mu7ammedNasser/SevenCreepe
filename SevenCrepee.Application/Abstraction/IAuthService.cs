using SevenCrepee.Application.DTOs;
using System.Threading.Tasks;

namespace SevenCrepee.Application.Abstraction
{
    public interface IAuthService
    {
        Task<GeneralResult> ConfirmEmailAsync(ConfirmEmailDto confirmEmailDto);
        Task<GeneralResult<LoginResponse>> LoginAsync(LoginRequest loginRequest);

        Task<GeneralResult<RegisterResponse>> RegisterAsync(RegisterRequest registerRequest);
    }
}
