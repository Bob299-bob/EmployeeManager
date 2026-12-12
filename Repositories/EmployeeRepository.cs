
using Employee.API.Data;
using Employee.API.Interfaces;
using EmployeeModel = Employee.API.Models.Employee;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmployeeModel>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .Where(e => e.IsActive)
                .OrderBy(e => e.Id)
                .ToListAsync();
        }

        public async Task<EmployeeModel?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmployeeModel?> GetByUserIdAsync(int userId)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>
                    e.UserId == userId && e.IsActive);
        }

        // Find employee by email
        public async Task<EmployeeModel?> GetByEmailAsync(string email)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task AddAsync(EmployeeModel employee)
        {
            await _context.Employees.AddAsync(employee);
        }

        public Task UpdateAsync(EmployeeModel employee)
        {
            _context.Employees.Update(employee);
            return Task.CompletedTask;
        }

        public async Task<bool> DepartmentExistsAsync(int departmentId)
        {
            return await _context.Departments
                .AnyAsync(d => d.Id == departmentId && d.IsActive);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
