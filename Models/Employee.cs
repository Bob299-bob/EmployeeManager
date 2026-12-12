
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [EmailAddress]
        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [Phone]
        [MaxLength(20)]
        public string? EmergencyContact { get; set; }

        [MaxLength(100)]
        public string? Designation { get; set; }

        public decimal? Salary { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Department Foreign Key
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        // User Foreign Key
        public int? UserId { get; set; }

        public User? User { get; set; }
    }
}
