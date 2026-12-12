
namespace Employee.API.DTOs.Employee
{
    public class EmployeeResponse
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public string Gender { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Address { get; set; }

        public string? EmergencyContact { get; set; }

        public string? Designation { get; set; }

        public decimal? Salary { get; set; }

        public bool IsActive { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public int? UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
