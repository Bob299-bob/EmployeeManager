
using Employee.API.DTOs.User;
using Employee.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("GeneralPolicy")]
    public class UserManagementController : ControllerBase
    {
        private readonly IUserManagementService _userService;

        public UserManagementController(
            IUserManagementService userService)
        {
            _userService = userService;
        }

        // GET: api/UserManagement/users
        // Admin can view all registered users
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            return Ok(users);
        }

        // GET: api/UserManagement/managers
        // Admin can view all managers
        [HttpGet("managers")]
        public async Task<IActionResult> GetManagers()
        {
            var managers = await _userService.GetManagersAsync();

            return Ok(managers);
        }

        // GET: api/UserManagement/employees
        // Admin can view all employee accounts
        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
        {
            var employees = await _userService.GetEmployeesAsync();

            return Ok(employees);
        }

        // POST: api/UserManagement/managers
        // Admin can create Manager accounts
        [HttpPost("managers")]
        public async Task<IActionResult> CreateManager(
            [FromBody] CreateManagerRequest request)
        {
            try
            {
                var manager =
                    await _userService.CreateManagerAsync(request);

                return StatusCode(201, new
                {
                    message = "Manager account created successfully.",
                    data = manager
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/UserManagement/users/{id}/role
        // Admin can change Employee and Manager roles
        [HttpPut("users/{id:int}/role")]
        public async Task<IActionResult> UpdateUserRole(
            int id,
            [FromBody] UpdateUserRoleRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid user ID."
                });
            }

            try
            {
                var user = await _userService.UpdateUserRoleAsync(
                    id, request);

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = "User not found."
                    });
                }

                return Ok(new
                {
                    message = "User role updated successfully.",
                    data = user
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/UserManagement/users/{id}/status
        // Admin can activate or deactivate accounts
        [HttpPut("users/{id:int}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            int id,
            [FromBody] UpdateUserStatusRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid user ID."
                });
            }

            try
            {
                var user = await _userService.UpdateUserStatusAsync(
                    id, request);

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = "User not found."
                    });
                }

                return Ok(new
                {
                    message = request.IsActive
                        ? "User account activated successfully."
                        : "User account deactivated successfully.",
                    data = user
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}
