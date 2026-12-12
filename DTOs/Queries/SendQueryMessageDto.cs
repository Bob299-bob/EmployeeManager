
using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTOs.Queries
{
    public class SendQueryMessageDto
    {
        [Required]
        [StringLength(2000, MinimumLength = 1)]
        public string Message { get; set; } = string.Empty;
    }
}
