
using System.ComponentModel.DataAnnotations;

namespace Employee.API.DTOs.User
{
    public class UpdateUserRoleRequest
    {
        [Required]
        [RegularExpression(
            "^(Manager|Employee)$",
            ErrorMessage = "Role must be Manager or Employee.")]
        public string Role { get; set; } = string.Empty;
    }
}
