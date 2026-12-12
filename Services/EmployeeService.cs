
using Employee.API.DTOs.Employee;
using Employee.API.Interfaces;
using EmployeeModel = Employee.API.Models.Employee;
using Microsoft.Extensions.Logging;

namespace Employee.API.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(
            IEmployeeRepository employeeRepository,
            IAuthRepository authRepository,
            ILogger<EmployeeService> logger)
        {
            _employeeRepository = employeeRepository;
            _authRepository = authRepository;
            _logger = logger;
        }

        // GET ALL EMPLOYEES
        public async Task<List<EmployeeResponse>> GetAllAsync()
        {
            var employees = await _employeeRepository.GetAllAsync();

            return employees
                .Select(MapToResponse)
                .ToList();
        }

        // GET EMPLOYEE BY ID
        public async Task<EmployeeResponse?> GetByIdAsync(int id)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null || !employee.IsActive)
            {
                return null;
            }

            return MapToResponse(employee);
        }

        // CREATE EMPLOYEE
        public async Task<EmployeeResponse> CreateAsync(
            CreateEmployeeRequest request)
        {
            if (request.DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Date of birth must be in the past.");
            }

            bool departmentExists =
                await _employeeRepository.DepartmentExistsAsync(
                    request.DepartmentId);

            if (!departmentExists)
            {
                throw new ArgumentException(
                    "Invalid or inactive department.");
            }

            string? email = string.IsNullOrWhiteSpace(request.Email)
                ? null
                : request.Email.Trim().ToLowerInvariant();

            int? userId = null;

            // Find an existing login account using email
            if (email != null)
            {
                var user =
                    await _authRepository.GetUserByEmailAsync(email);

                if (user != null)
                {
                    // Only Employee accounts can be linked
                    if (user.Role?.Name != "Employee")
                    {
                        throw new InvalidOperationException(
                            "This email belongs to a non-employee account.");
                    }

                    var existingEmployee =
                        await _employeeRepository.GetByUserIdAsync(user.Id);

                    if (existingEmployee != null)
                    {
                        throw new InvalidOperationException(
                            "This user already has an employee profile.");
                    }

                    userId = user.Id;
                }
            }

            var employee = new EmployeeModel
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                DateOfBirth = request.DateOfBirth,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber,
                Email = email,
                Address = request.Address,
                EmergencyContact = request.EmergencyContact,
                Designation = request.Designation,
                Salary = request.Salary,
                DepartmentId = request.DepartmentId,
                UserId = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _employeeRepository.AddAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            var savedEmployee =
                await _employeeRepository.GetByIdAsync(employee.Id);

            return MapToResponse(savedEmployee!);
        }

        // UPDATE EMPLOYEE
        public async Task<EmployeeResponse?> UpdateAsync(
            int id,
            UpdateEmployeeRequest request)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null || !employee.IsActive)
            {
                return null;
            }

            if (request.DateOfBirth >= DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "Date of birth must be in the past.");
            }

            bool departmentExists =
                await _employeeRepository.DepartmentExistsAsync(
                    request.DepartmentId);

            if (!departmentExists)
            {
                throw new ArgumentException(
                    "Invalid or inactive department.");
            }

            employee.FirstName = request.FirstName.Trim();
            employee.LastName = request.LastName.Trim();
            employee.DateOfBirth = request.DateOfBirth;
            employee.Gender = request.Gender;
            employee.PhoneNumber = request.PhoneNumber;
            employee.Email = string.IsNullOrWhiteSpace(request.Email)
                ? null
                : request.Email.Trim().ToLowerInvariant();
            employee.Address = request.Address;
            employee.EmergencyContact = request.EmergencyContact;
            employee.Designation = request.Designation;
            employee.Salary = request.Salary;
            employee.DepartmentId = request.DepartmentId;

            await _employeeRepository.UpdateAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            var updatedEmployee =
                await _employeeRepository.GetByIdAsync(id);

            return MapToResponse(updatedEmployee!);
        }

        // DELETE EMPLOYEE (SOFT DELETE)
        public async Task<bool> DeleteAsync(int id)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null || !employee.IsActive)
            {
                return false;
            }

            employee.IsActive = false;

            await _employeeRepository.UpdateAsync(employee);
            await _employeeRepository.SaveChangesAsync();

            return true;
        }

        // GET LOGGED-IN EMPLOYEE PROFILE
        public async Task<EmployeeResponse?> GetMyProfileAsync(int userId)
        {
            var employee =
                await _employeeRepository.GetByUserIdAsync(userId);

            if (employee == null)
            {
                return null;
            }

            return MapToResponse(employee);
        }

        // MAP ENTITY TO RESPONSE DTO
        private static EmployeeResponse MapToResponse(
            EmployeeModel employee)
        {
            return new EmployeeResponse
            {
                Id = employee.Id,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                Gender = employee.Gender,
                PhoneNumber = employee.PhoneNumber,
                Email = employee.Email,
                Address = employee.Address,
                EmergencyContact = employee.EmergencyContact,
                Designation = employee.Designation,
                Salary = employee.Salary,
                IsActive = employee.IsActive,
                DepartmentId = employee.DepartmentId,
                DepartmentName = employee.Department?.Name ?? string.Empty,
                UserId = employee.UserId,
                CreatedAt = employee.CreatedAt
            };
        }
    }
}
