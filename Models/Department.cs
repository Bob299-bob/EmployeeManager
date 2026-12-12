
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // One Department can have Multiple Employees
        public ICollection<Employee> Employees { get; set; }
            = new List<Employee>();
    }
}
