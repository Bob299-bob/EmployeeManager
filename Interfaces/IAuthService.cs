
using Employee.API.DTOs.Auth;

namespace Employee.API.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);

        Task<AuthResponse> LoginAsync(LoginRequest request);

        Task<AuthResponse> RefreshTokenAsync(
            RefreshTokenRequest request);

        Task LogoutAsync(RefreshTokenRequest request);
    }
}
