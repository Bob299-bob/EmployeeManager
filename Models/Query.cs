
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class Query
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        // Navigation Properties

        public Employee? Employee { get; set; }

        public ICollection<QueryMessage> Messages { get; set; }
            = new List<QueryMessage>();

        public ICollection<Notification> Notifications { get; set; }
            = new List<Notification>();
    }
}
