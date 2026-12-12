
using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTOs.Queries
{
    public class CreateQueryDto
    {
        [Required]
        [StringLength(200, MinimumLength = 3)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        [StringLength(1000, MinimumLength = 5)]
        public string Description { get; set; } = string.Empty;
    }
}
