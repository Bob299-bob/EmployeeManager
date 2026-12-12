
using System.Security.Claims;
using Employee.API.DTOs.Employee;
using Employee.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Employee.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [EnableRateLimiting("GeneralPolicy")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;

        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: api/Employees
        // Admin and Manager can view all employees
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeService.GetAllAsync();
            return Ok(employees);
        }

        // GET: api/Employees/my-profile
        // Employee can view own profile
        [HttpGet("my-profile")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            var employee =
                await _employeeService.GetMyProfileAsync(userId);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee profile not found."
                });
            }

            return Ok(employee);
        }

        // GET: api/Employees/5
        // Admin and Manager can view employee details
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid employee ID."
                });
            }

            var employee = await _employeeService.GetByIdAsync(id);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(employee);
        }

        // POST: api/Employees
        // Admin and Manager can create employees
        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmployeeRequest request)
        {
            var employee = await _employeeService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = employee.Id },
                employee);
        }

        // PUT: api/Employees/5
        // Admin and Manager can update employees
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateEmployeeRequest request)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid employee ID."
                });
            }

            var employee =
                await _employeeService.UpdateAsync(id, request);

            if (employee == null)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(new
            {
                message = "Employee updated successfully.",
                data = employee
            });
        }

        // DELETE: api/Employees/5
        // Only Admin can delete/deactivate employees
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid employee ID."
                });
            }

            bool deleted = await _employeeService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Employee not found."
                });
            }

            return Ok(new
            {
                message = "Employee deactivated successfully."
            });
        }
    }
}
