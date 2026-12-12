
namespace Employee.API.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int RoleId { get; set; }

        // Navigation Property
        public Role? Role { get; set; }

        // Account Lockout Fields
        public int FailedLoginAttempts { get; set; } = 0;

        public DateTime? LockoutEnd { get; set; }

        // Password Reset Fields
        public string? PasswordResetTokenHash { get; set; }

        public DateTime? PasswordResetTokenExpiry { get; set; }

        // One User can have one Employee Profile
        public Employee? Employee { get; set; }

        // Refresh Tokens
        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>();
    }
}
