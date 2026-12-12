
using System.ComponentModel.DataAnnotations;

namespace Employee.API.Models
{
    public class Role
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        // One Role can have Multiple Users
        public ICollection<User> Users { get; set; }
            = new List<User>();
    }
}
