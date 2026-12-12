
using Employee.API.Models;
using EmployeeModel = Employee.API.Models.Employee;

namespace Employee.API.Interfaces
{
    public interface IAuthRepository
    {
        Task<User?> GetUserByEmailAsync(string email);

        Task<User?> GetUserByIdAsync(int userId);

        Task<Role?> GetRoleByNameAsync(string roleName);

        Task AddUserAsync(User user);

        Task<EmployeeModel?> GetEmployeeByEmailAsync(string email);

        Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash);

        Task AddRefreshTokenAsync(RefreshToken refreshToken);

        Task SaveChangesAsync();
    }
}
