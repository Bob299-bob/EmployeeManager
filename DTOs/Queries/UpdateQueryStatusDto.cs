
using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTOs.Queries
{
    public class UpdateQueryStatusDto
    {
        [Required]
        [RegularExpression(
            "^(Open|InProgress|Resolved|Closed)$",
            ErrorMessage = "Invalid query status."
        )]
        public string Status { get; set; } = string.Empty;
    }
}
