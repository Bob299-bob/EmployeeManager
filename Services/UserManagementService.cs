
using Employee.API.DTOs.User;
using Employee.API.Interfaces;
using Employee.API.Models;

namespace Employee.API.Services
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserManagementRepository _userRepository;

        public UserManagementService(
            IUserManagementRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Get all users
        public async Task<List<UserManagementResponse>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users
                .Select(user => MapToResponse(user))
                .ToList();
        }

        // Get all Managers
        public async Task<List<UserManagementResponse>> GetManagersAsync()
        {
            var users = await _userRepository
                .GetUsersByRoleAsync("Manager");

            return users
                .Select(user => MapToResponse(user))
                .ToList();
        }

        // Get all Employee accounts
        public async Task<List<UserManagementResponse>> GetEmployeesAsync()
        {
            var users = await _userRepository
                .GetUsersByRoleAsync("Employee");

            return users
                .Select(user => MapToResponse(user))
                .ToList();
        }

        // Admin creates a Manager account
        public async Task<UserManagementResponse> CreateManagerAsync(
            CreateManagerRequest request)
        {
            string email = request.Email.Trim().ToLowerInvariant();

            // Check duplicate email
            bool emailExists =
                await _userRepository.EmailExistsAsync(email);

            if (emailExists)
            {
                throw new InvalidOperationException(
                    "An account with this email already exists.");
            }

            // Get Manager role
            var managerRole =
                await _userRepository.GetRoleByNameAsync("Manager");

            if (managerRole == null)
            {
                throw new InvalidOperationException(
                    "Manager role was not found in the database.");
            }

            // Create Manager account
            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                    request.Password),
                RoleId = managerRole.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddUserAsync(user);
            await _userRepository.SaveChangesAsync();

            return MapToResponse(user, "Manager");
        }

        // Admin changes Employee/Manager role
        public async Task<UserManagementResponse?> UpdateUserRoleAsync(
            int userId,
            UpdateUserRoleRequest request)
        {
            var user =
                await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            // Protect Admin account
            if (user.Role?.Name == "Admin")
            {
                throw new InvalidOperationException(
                    "Admin account roles cannot be changed here.");
            }

            string newRoleName = request.Role.Trim();

            // Only Manager and Employee roles are allowed
            if (newRoleName != "Manager" &&
                newRoleName != "Employee")
            {
                throw new InvalidOperationException(
                    "Only Manager and Employee roles are allowed.");
            }

            var newRole =
                await _userRepository.GetRoleByNameAsync(newRoleName);

            if (newRole == null)
            {
                throw new InvalidOperationException(
                    $"{newRoleName} role was not found.");
            }

            // Update role
            user.RoleId = newRole.Id;
            user.Role = newRole;

            // Revoke existing refresh tokens
            RevokeActiveRefreshTokens(user);

            await _userRepository.SaveChangesAsync();

            return MapToResponse(user, newRoleName);
        }

        // Admin activates/deactivates an account
        public async Task<UserManagementResponse?> UpdateUserStatusAsync(
            int userId,
            UpdateUserStatusRequest request)
        {
            var user =
                await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            // Protect Admin accounts
            if (user.Role?.Name == "Admin")
            {
                throw new InvalidOperationException(
                    "Admin accounts cannot be deactivated here.");
            }

            // Update account status
            user.IsActive = request.IsActive;

            // Revoke refresh tokens when deactivating
            if (!request.IsActive)
            {
                RevokeActiveRefreshTokens(user);
            }

            await _userRepository.SaveChangesAsync();

            return MapToResponse(user);
        }

        // Revoke all active refresh tokens
        private static void RevokeActiveRefreshTokens(User user)
        {
            foreach (var token in user.RefreshTokens)
            {
                if (token.RevokedAt == null)
                {
                    token.RevokedAt = DateTime.UtcNow;
                }
            }
        }

        // Convert User model to safe response DTO
        private static UserManagementResponse MapToResponse(
            User user,
            string? roleName = null)
        {
            return new UserManagementResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = roleName ?? user.Role?.Name ?? "Unknown",
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
