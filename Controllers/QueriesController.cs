
using System.Security.Claims;
using Employee.API.DTOs.Queries;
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
    public class QueriesController : ControllerBase
    {
        private readonly IQueryService _queryService;

        public QueriesController(IQueryService queryService)
        {
            _queryService = queryService;
        }

        // Get logged-in user's ID from JWT

        private bool TryGetUserId(out int userId)
        {
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            return int.TryParse(userIdValue, out userId);
        }


        // POST: api/Queries
        // Employee creates a new query

        [HttpPost]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> Create(
            [FromBody] CreateQueryDto dto)
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var query = await _queryService.CreateQueryAsync(
                    userId, dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = query.Id },
                    new
                    {
                        message = "Query submitted successfully.",
                        data = query
                    });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // GET: api/Queries/my
        // Employee views own queries

        [HttpGet("my")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyQueries()
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var queries = await _queryService.GetMyQueriesAsync(userId);

                return Ok(queries);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // GET: api/Queries
        // Manager and Admin view all queries

        [HttpGet]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> GetAll()
        {
            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var queries = await _queryService.GetAllQueriesAsync(userId);

                return Ok(queries);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }


        // GET: api/Queries/5
        // Employee views own query
        // Manager/Admin can view any query

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Employee,Manager,Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid query ID."
                });
            }

            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var query = await _queryService.GetQueryByIdAsync(
                    id, userId);

                return Ok(query);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }


        // POST: api/Queries/5/messages
        // Employee, Manager and Admin can send messages

        [HttpPost("{id:int}/messages")]
        [Authorize(Roles = "Employee,Manager,Admin")]
        public async Task<IActionResult> SendMessage(
            int id,
            [FromBody] SendQueryMessageDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid query ID."
                });
            }

            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var query = await _queryService.SendMessageAsync(
                    id, userId, dto);

                return Ok(new
                {
                    message = "Message sent successfully.",
                    data = query
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // PATCH: api/Queries/5/status
        // Only Manager and Admin can update status

        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Manager,Admin")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] UpdateQueryStatusDto dto)
        {
            if (id <= 0)
            {
                return BadRequest(new
                {
                    message = "Invalid query ID."
                });
            }

            if (!TryGetUserId(out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user token."
                });
            }

            try
            {
                var query = await _queryService.UpdateStatusAsync(
                    id, userId, dto);

                return Ok(new
                {
                    message = "Query status updated successfully.",
                    data = query
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
