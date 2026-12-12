
using Employee.API.DTOs.Auth;
using Employee.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/Auth/register
        [HttpPost("register")]
        [EnableRateLimiting("RegisterPolicy")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            var response =
                await _authService.RegisterAsync(request);

            return Ok(new
            {
                message = "Registration successful.",
                data = response
            });
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        [EnableRateLimiting("LoginPolicy")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var response =
                await _authService.LoginAsync(request);

            return Ok(new
            {
                message = "Login successful.",
                data = response
            });
        }

        // POST: api/Auth/refresh-token
        [HttpPost("refresh-token")]
        [EnableRateLimiting("GeneralPolicy")]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenRequest request)
        {
            var response =
                await _authService.RefreshTokenAsync(request);

            return Ok(new
            {
                message = "Token refreshed successfully.",
                data = response
            });
        }

        // POST: api/Auth/logout
        [HttpPost("logout")]
        [EnableRateLimiting("GeneralPolicy")]
        public async Task<IActionResult> Logout(
            [FromBody] RefreshTokenRequest request)
        {
            await _authService.LogoutAsync(request);

            return Ok(new
            {
                message = "Logout successful."
            });
        }
    }
}
