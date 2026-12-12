
using Employee.API.Models;

namespace Employee.API.Interfaces
{
    public interface IUserManagementRepository
    {
        Task<List<User>> GetAllUsersAsync();

        Task<List<User>> GetUsersByRoleAsync(string roleName);

        Task<User?> GetUserByIdAsync(int id);

        Task<bool> EmailExistsAsync(string email);

        Task<bool> RoleExistsAsync(string roleName);

        Task<Role?> GetRoleByNameAsync(string roleName);

        Task AddUserAsync(User user);

        Task SaveChangesAsync();
    }
}
