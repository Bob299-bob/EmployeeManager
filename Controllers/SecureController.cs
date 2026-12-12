
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Employee.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [EnableRateLimiting("GeneralPolicy")]
    public class SecureController : ControllerBase
    {
        // Any authenticated user can access this endpoint
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok(new
            {
                message = "You are authenticated.",
                userId = User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                name = User.Identity?.Name,
                role = User.FindFirst(
                    System.Security.Claims.ClaimTypes.Role)?.Value
            });
        }

        // Only Admin can access
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public IActionResult AdminAccess()
        {
            return Ok(new
            {
                message = "Welcome Admin! You have access."
            });
        }

        // Only Manager can access
        [HttpGet("manager")]
        [Authorize(Roles = "Manager")]
        public IActionResult ManagerAccess()
        {
            return Ok(new
            {
                message = "Welcome Manager! You have access."
            });
        }

        // Only Employee can access
        [HttpGet("employee")]
        [Authorize(Roles = "Employee")]
        public IActionResult EmployeeAccess()
        {
            return Ok(new
            {
                message = "Welcome Employee! You have access."
            });
        }

        // Admin or Manager can access
        [HttpGet("management")]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult ManagementAccess()
        {
            return Ok(new
            {
                message = "Welcome! You have management access."
            });
        }
    }
}
