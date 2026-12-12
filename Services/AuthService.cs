
using Employee.API.DTOs.Auth;
using Employee.API.Interfaces;
using Employee.API.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;

namespace Employee.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IAuthRepository authRepository,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _authRepository = authRepository;
            _configuration = configuration;
            _logger = logger;
        }

        // REGISTER
        public async Task<AuthResponse> RegisterAsync(
            RegisterRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            // Check existing account
            var existingUser =
                await _authRepository.GetUserByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists. Please login.");
            }

            // Find existing Employee record
            var employee =
                await _authRepository.GetEmployeeByEmailAsync(email);

            // Employee record must exist
            if (employee == null)
            {
                throw new InvalidOperationException(
                    "Your employee details are not registered. Please contact Admin or Manager.");
            }

            // Employee must not already have an account
            if (employee.UserId != null)
            {
                throw new InvalidOperationException(
                    "This employee already has an account. Please login.");
            }

            // Get Employee role
            var employeeRole =
                await _authRepository.GetRoleByNameAsync("Employee");

            if (employeeRole == null)
            {
                throw new InvalidOperationException(
                    "Employee role was not found.");
            }

            // Create User
            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(request.Password),
                RoleId = employeeRole.Id,
                Role = employeeRole,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Save User first to generate UserId
            await _authRepository.AddUserAsync(user);
            await _authRepository.SaveChangesAsync();

            // Link existing Employee record
            employee.UserId = user.Id;

            await _authRepository.SaveChangesAsync();

            return await GenerateTokensAsync(user);
        }

        // LOGIN
        public async Task<AuthResponse> LoginAsync(
            LoginRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            var user =
                await _authRepository.GetUserByEmailAsync(email);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "Your account is inactive.");
            }

            // Check account lockout
            if (user.LockoutEnd.HasValue)
            {
                if (user.LockoutEnd.Value > DateTime.UtcNow)
                {
                    throw new UnauthorizedAccessException(
                        "Account is temporarily locked. Try again later.");
                }

                // Lockout expired
                user.LockoutEnd = null;
                user.FailedLoginAttempts = 0;

                await _authRepository.SaveChangesAsync();
            }

            // Verify password
            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.PasswordHash);

            if (!isPasswordValid)
            {
                user.FailedLoginAttempts++;

                // Lock account after 5 failed attempts
                if (user.FailedLoginAttempts >= 5)
                {
                    user.LockoutEnd =
                        DateTime.UtcNow.AddMinutes(15);

                    await _authRepository.SaveChangesAsync();

                    throw new UnauthorizedAccessException(
                        "Too many failed attempts. Account locked for 15 minutes.");
                }

                await _authRepository.SaveChangesAsync();

                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            // Reset failed attempts after successful login
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;

            await _authRepository.SaveChangesAsync();

            return await GenerateTokensAsync(user);
        }

        // REFRESH TOKEN
        public async Task<AuthResponse> RefreshTokenAsync(
            RefreshTokenRequest request)
        {
            string tokenHash = HashToken(request.RefreshToken);

            var storedToken =
                await _authRepository.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid refresh token.");
            }

            if (storedToken.RevokedAt != null)
            {
                throw new UnauthorizedAccessException(
                    "Refresh token has already been revoked.");
            }

            if (storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException(
                    "Refresh token has expired.");
            }

            var user =
                await _authRepository.GetUserByIdAsync(storedToken.UserId);

            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "User account is not available.");
            }

            // Revoke old refresh token
            storedToken.RevokedAt = DateTime.UtcNow;

            await _authRepository.SaveChangesAsync();

            // Generate new access and refresh tokens
            return await GenerateTokensAsync(user);
        }

        // LOGOUT
        public async Task LogoutAsync(
            RefreshTokenRequest request)
        {
            string tokenHash = HashToken(request.RefreshToken);

            var storedToken =
                await _authRepository.GetRefreshTokenByHashAsync(tokenHash);

            if (storedToken == null)
            {
                return;
            }

            if (storedToken.RevokedAt == null)
            {
                storedToken.RevokedAt = DateTime.UtcNow;

                await _authRepository.SaveChangesAsync();
            }
        }

        // GENERATE JWT + REFRESH TOKEN
        private async Task<AuthResponse> GenerateTokensAsync(User user)
        {
            string? secretKey =
                _configuration["Jwt:Key"];

            string? issuer =
                _configuration["Jwt:Issuer"];

            string? audience =
                _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(secretKey) ||
                Encoding.UTF8.GetByteCount(secretKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT key must contain at least 32 bytes.");
            }

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT issuer or audience is missing.");
            }

            int accessTokenMinutes =
                _configuration.GetValue<int?>(
                    "Jwt:AccessTokenExpiryMinutes") ?? 15;

            int refreshTokenDays =
                _configuration.GetValue<int?>(
                    "Jwt:RefreshTokenExpiryDays") ?? 7;

            if (accessTokenMinutes <= 0 || refreshTokenDays <= 0)
            {
                throw new InvalidOperationException(
                    "JWT expiry settings must be greater than zero.");
            }

            DateTime now = DateTime.UtcNow;

            DateTime accessTokenExpiry =
                now.AddMinutes(accessTokenMinutes);

            DateTime refreshTokenExpiry =
                now.AddDays(refreshTokenDays);

            // JWT claims
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Name),

                new Claim(
                    ClaimTypes.Email,
                    user.Email),

                new Claim(
                    ClaimTypes.Role,
                    user.Role?.Name ?? "Employee")
            };

            // Create JWT
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: now,
                expires: accessTokenExpiry,
                signingCredentials: credentials);

            string accessToken =
                new JwtSecurityTokenHandler().WriteToken(token);

            // Generate random refresh token
            byte[] randomBytes = new byte[64];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            string refreshToken =
                Convert.ToBase64String(randomBytes);

            // Store only the hash in database
            var refreshTokenEntity = new RefreshToken
            {
                TokenHash = HashToken(refreshToken),
                UserId = user.Id,
                CreatedAt = now,
                ExpiresAt = refreshTokenExpiry,
                RevokedAt = null
            };

            await _authRepository.AddRefreshTokenAsync(
                refreshTokenEntity);

            await _authRepository.SaveChangesAsync();

            // Return actual refresh token to client
            return new AuthResponse
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role?.Name ?? "Employee",
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = accessTokenExpiry,
                RefreshTokenExpiry = refreshTokenExpiry
            };
        }

        // HASH REFRESH TOKEN
        private static string HashToken(string token)
        {
            using var sha256 = SHA256.Create();

            byte[] bytes = Encoding.UTF8.GetBytes(token);

            byte[] hash = sha256.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }
    }
}
