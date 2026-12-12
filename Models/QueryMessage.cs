
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class QueryMessage
    {
        public int Id { get; set; }

        [Required]
        public int QueryId { get; set; }

        [Required]
        public int SenderUserId { get; set; }

        [Required]
        [MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties

        public Query? Query { get; set; }

        public User? SenderUser { get; set; }
    }
}
