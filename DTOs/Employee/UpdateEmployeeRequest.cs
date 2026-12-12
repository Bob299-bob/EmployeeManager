
using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTOs.Employee
{
    public class UpdateEmployeeRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }

        [Phone]
        [StringLength(20)]
        public string? EmergencyContact { get; set; }

        [StringLength(100)]
        public string? Designation { get; set; }

        [Range(0, 999999999)]
        public decimal? Salary { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }
    }
}
