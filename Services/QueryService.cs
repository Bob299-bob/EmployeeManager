
using Employee.API.DTOs.Queries;
using Employee.API.Interfaces;
using Employee.API.Models;

namespace Employee.API.Services
{
    public class QueryService : IQueryService
    {
        private readonly IQueryRepository _queryRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public QueryService(
            IQueryRepository queryRepository,
            IEmployeeRepository employeeRepository)
        {
            _queryRepository = queryRepository;
            _employeeRepository = employeeRepository;
        }

        // 1. Create a new query (Employee only)
        public async Task<QueryResponseDto> CreateQueryAsync(
            int userId,
            CreateQueryDto dto)
        {
            var user = await GetActiveUserAsync(userId);

            if (user.Role?.Name != "Employee")
            {
                throw new UnauthorizedAccessException(
                    "Only employees can create queries.");
            }

            var employee = await _employeeRepository
                .GetByUserIdAsync(userId);

            if (employee == null)
            {
                throw new KeyNotFoundException(
                    "Employee profile not found.");
            }

            var query = new Query
            {
                // Set only the foreign key.
                // Do not assign Employee = employee here.
                EmployeeId = employee.Id,

                Subject = dto.Subject,
                Description = dto.Description,
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };

            // Save the new Query first.
            await _queryRepository.AddQueryAsync(query);
            await _queryRepository.SaveChangesAsync();

            // Notify all Managers and Admins.
            await NotifyManagersAndAdminsAsync(
                query,
                user.Name);

            await _queryRepository.SaveChangesAsync();

            // Reload the saved query with its related data.
            var savedQuery = await _queryRepository
                .GetByIdAsync(query.Id);

            if (savedQuery == null)
            {
                throw new KeyNotFoundException("Query not found.");
            }

            return MapQuery(savedQuery);
        }

        // 2. Get queries of logged-in Employee
        public async Task<List<QueryResponseDto>> GetMyQueriesAsync(
            int userId)
        {
            var user = await GetActiveUserAsync(userId);

            if (user.Role?.Name != "Employee")
            {
                throw new UnauthorizedAccessException(
                    "Only employees can view their own queries.");
            }

            var employee = await _employeeRepository
                .GetByUserIdAsync(userId);

            if (employee == null)
            {
                throw new KeyNotFoundException(
                    "Employee profile not found.");
            }

            var queries = await _queryRepository
                .GetEmployeeQueriesAsync(employee.Id);

            return queries.Select(MapQuery).ToList();
        }

        // 3. Get all queries (Manager and Admin)
        public async Task<List<QueryResponseDto>> GetAllQueriesAsync(
            int userId)
        {
            await EnsureManagerOrAdminAsync(userId);

            var queries = await _queryRepository
                .GetAllQueriesAsync();

            return queries.Select(MapQuery).ToList();
        }

        // 4. Get query details
        public async Task<QueryResponseDto> GetQueryByIdAsync(
            int queryId,
            int userId)
        {
            var user = await GetActiveUserAsync(userId);

            var query = await _queryRepository
                .GetByIdAsync(queryId);

            if (query == null)
            {
                throw new KeyNotFoundException(
                    "Query not found.");
            }

            if (user.Role?.Name == "Employee")
            {
                var employee = await _employeeRepository
                    .GetByUserIdAsync(userId);

                if (employee == null ||
                    query.EmployeeId != employee.Id)
                {
                    throw new UnauthorizedAccessException(
                        "You can only view your own queries.");
                }
            }
            else if (user.Role?.Name != "Manager" &&
                     user.Role?.Name != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to view this query.");
            }

            return MapQuery(query);
        }

        // 5. Send message in a query conversation
        public async Task<QueryResponseDto> SendMessageAsync(
            int queryId,
            int userId,
            SendQueryMessageDto dto)
        {
            var user = await GetActiveUserAsync(userId);

            var query = await _queryRepository
                .GetByIdAsync(queryId);

            if (query == null)
            {
                throw new KeyNotFoundException(
                    "Query not found.");
            }

            var roleName = user.Role?.Name;

            if (roleName == "Employee")
            {
                var employee = await _employeeRepository
                    .GetByUserIdAsync(userId);

                if (employee == null ||
                    query.EmployeeId != employee.Id)
                {
                    throw new UnauthorizedAccessException(
                        "You can only reply to your own queries.");
                }
            }
            else if (roleName != "Manager" &&
                     roleName != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "You are not allowed to send messages.");
            }

            if (query.Status == "Closed")
            {
                throw new InvalidOperationException(
                    "This query is closed. You cannot send messages.");
            }

            var message = new QueryMessage
            {
                QueryId = queryId,
                SenderUserId = userId,
                Message = dto.Message,
                SentAt = DateTime.UtcNow
            };

            await _queryRepository.AddMessageAsync(message);

            query.UpdatedAt = DateTime.UtcNow;

            await _queryRepository.UpdateQueryAsync(query);

            // Employee sends a message:
            // Notify Managers and Admins.
            if (roleName == "Employee")
            {
                await NotifyManagersAndAdminsAsync(
                    query,
                    user.Name);
            }
            else
            {
                // Manager/Admin sends a message:
                // Notify the Employee.
                if (query.Employee?.UserId != null)
                {
                    var notification = new Notification
                    {
                        UserId = query.Employee.UserId.Value,
                        QueryId = query.Id,
                        Title = "New Reply to Your Query",
                        Message = $"{user.Name} replied to your query: {query.Subject}",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    await _queryRepository
                        .AddNotificationAsync(notification);
                }
            }

            await _queryRepository.SaveChangesAsync();

            var updatedQuery = await _queryRepository
                .GetByIdAsync(queryId);

            if (updatedQuery == null)
            {
                throw new KeyNotFoundException(
                    "Query not found.");
            }

            return MapQuery(updatedQuery);
        }

        // 6. Update query status (Manager and Admin)
        public async Task<QueryResponseDto> UpdateStatusAsync(
            int queryId,
            int userId,
            UpdateQueryStatusDto dto)
        {
            var user = await EnsureManagerOrAdminAsync(userId);

            var query = await _queryRepository
                .GetByIdAsync(queryId);

            if (query == null)
            {
                throw new KeyNotFoundException(
                    "Query not found.");
            }

            query.Status = dto.Status;
            query.UpdatedAt = DateTime.UtcNow;

            if (dto.Status == "Closed")
            {
                query.ClosedAt = DateTime.UtcNow;
            }
            else
            {
                query.ClosedAt = null;
            }

            await _queryRepository.UpdateQueryAsync(query);

            // Notify Employee about status update.
            if (query.Employee?.UserId != null)
            {
                var notification = new Notification
                {
                    UserId = query.Employee.UserId.Value,
                    QueryId = query.Id,
                    Title = "Query Status Updated",
                    Message = $"{user.Name} changed your query status to {dto.Status}.",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                await _queryRepository
                    .AddNotificationAsync(notification);
            }

            await _queryRepository.SaveChangesAsync();

            var updatedQuery = await _queryRepository
                .GetByIdAsync(queryId);

            if (updatedQuery == null)
            {
                throw new KeyNotFoundException(
                    "Query not found.");
            }

            return MapQuery(updatedQuery);
        }

        // Helper: Get active logged-in user
        private async Task<User> GetActiveUserAsync(int userId)
        {
            var user = await _queryRepository
                .GetUserByIdAsync(userId);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "User not found or inactive.");
            }

            return user;
        }

        // Helper: Check Manager/Admin role
        private async Task<User> EnsureManagerOrAdminAsync(
            int userId)
        {
            var user = await GetActiveUserAsync(userId);

            if (user.Role?.Name != "Manager" &&
                user.Role?.Name != "Admin")
            {
                throw new UnauthorizedAccessException(
                    "Only Managers and Admins can perform this action.");
            }

            return user;
        }

        // Helper: Notify Managers and Admins
        private async Task NotifyManagersAndAdminsAsync(
            Query query,
            string senderName)
        {
            var users = await _queryRepository
                .GetUsersByRoleNamesAsync(
                    new List<string> { "Manager", "Admin" });

            foreach (var manager in users)
            {
                var notification = new Notification
                {
                    UserId = manager.Id,
                    QueryId = query.Id,
                    Title = "New Employee Query",
                    Message = $"{senderName} created or updated a query: {query.Subject}",
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                await _queryRepository
                    .AddNotificationAsync(notification);
            }
        }

        // Helper: Convert Query model to response DTO
        private QueryResponseDto MapQuery(Query query)
        {
            return new QueryResponseDto
            {
                Id = query.Id,
                EmployeeId = query.EmployeeId,

                EmployeeName = query.Employee != null
                    ? $"{query.Employee.FirstName} {query.Employee.LastName}"
                    : string.Empty,

                Subject = query.Subject,
                Description = query.Description,
                Status = query.Status,
                CreatedAt = query.CreatedAt,
                UpdatedAt = query.UpdatedAt,
                ClosedAt = query.ClosedAt,

                Messages = query.Messages
                    .Select(message => new QueryMessageResponseDto
                    {
                        Id = message.Id,
                        SenderUserId = message.SenderUserId,

                        SenderName = message.SenderUser?.Name
                            ?? string.Empty,

                        SenderRole = message.SenderUser?.Role?.Name
                            ?? string.Empty,

                        Message = message.Message,
                        SentAt = message.SentAt
                    })
                    .ToList()
            };
        }
    }
}
