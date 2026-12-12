
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }

        [Required]
        public string TokenHash { get; set; } = string.Empty;

        public int UserId { get; set; }

        // Navigation Property
        public User? User { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RevokedAt { get; set; }

        public bool IsRevoked => RevokedAt != null;
    }
}
