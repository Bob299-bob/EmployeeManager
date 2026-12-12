
using EmployeeModel = Employee.API.Models.Employee;

namespace Employee.API.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<List<EmployeeModel>> GetAllAsync();

        Task<EmployeeModel?> GetByIdAsync(int id);

        Task<EmployeeModel?> GetByUserIdAsync(int userId);

        Task<EmployeeModel?> GetByEmailAsync(string email);

        Task AddAsync(EmployeeModel employee);

        Task UpdateAsync(EmployeeModel employee);

        Task<bool> DepartmentExistsAsync(int departmentId);

        Task SaveChangesAsync();
    }
}
