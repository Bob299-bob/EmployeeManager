
using Employee.API.DTOs.User;

namespace Employee.API.Interfaces
{
    public interface IUserManagementService
    {
        Task<List<UserManagementResponse>> GetAllUsersAsync();

        Task<List<UserManagementResponse>> GetManagersAsync();

        Task<List<UserManagementResponse>> GetEmployeesAsync();

        Task<UserManagementResponse> CreateManagerAsync(
            CreateManagerRequest request);

        Task<UserManagementResponse?> UpdateUserRoleAsync(
            int userId,
            UpdateUserRoleRequest request);

        Task<UserManagementResponse?> UpdateUserStatusAsync(
            int userId,
            UpdateUserStatusRequest request);
    }
}
