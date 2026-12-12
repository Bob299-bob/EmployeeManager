
using Employee.API.Data;
using Employee.API.Interfaces;
using Employee.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Repositories
{
    public class QueryRepository : IQueryRepository
    {
        private readonly ApplicationDbContext _context;

        public QueryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all queries (Manager/Admin)

        public async Task<List<Query>> GetAllQueriesAsync()
        {
            return await _context.Queries
                .Include(q => q.Employee)
                .Include(q => q.Messages)
                    .ThenInclude(m => m.SenderUser)
                        .ThenInclude(u => u!.Role)
                .AsNoTracking()
                .OrderByDescending(q => q.UpdatedAt ?? q.CreatedAt)
                .ToListAsync();
        }

        // Get employee's own queries

        public async Task<List<Query>> GetEmployeeQueriesAsync(int employeeId)
        {
            return await _context.Queries
                .Include(q => q.Employee)
                .Include(q => q.Messages)
                    .ThenInclude(m => m.SenderUser)
                        .ThenInclude(u => u!.Role)
                .AsNoTracking()
                .Where(q => q.EmployeeId == employeeId)
                .OrderByDescending(q => q.UpdatedAt ?? q.CreatedAt)
                .ToListAsync();
        }

        // Get query by ID

        public async Task<Query?> GetByIdAsync(int queryId)
        {
            return await _context.Queries
                .Include(q => q.Employee)
                .Include(q => q.Messages)
                    .ThenInclude(m => m.SenderUser)
                        .ThenInclude(u => u!.Role)
                .FirstOrDefaultAsync(q => q.Id == queryId);
        }

        // Add query

        public async Task AddQueryAsync(Query query)
        {
            await _context.Queries.AddAsync(query);
        }

        // Update query

        public Task UpdateQueryAsync(Query query)
        {
            _context.Queries.Update(query);
            return Task.CompletedTask;
        }

        // Add message

        public async Task AddMessageAsync(QueryMessage message)
        {
            await _context.QueryMessages.AddAsync(message);
        }

        // Get messages

        public async Task<List<QueryMessage>> GetMessagesAsync(int queryId)
        {
            return await _context.QueryMessages
                .Include(m => m.SenderUser)
                    .ThenInclude(u => u!.Role)
                .AsNoTracking()
                .Where(m => m.QueryId == queryId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        // Get user by ID

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive);
        }

        // Get users by role names

        public async Task<List<User>> GetUsersByRoleNamesAsync(
            List<string> roleNames)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Where(u =>
                    u.IsActive &&
                    u.Role != null &&
                    roleNames.Contains(u.Role.Name))
                .ToListAsync();
        }

        // Add notification

        public async Task AddNotificationAsync(Notification notification)
        {
            await _context.Notifications.AddAsync(notification);
        }

        // Get user notifications

        public async Task<List<Notification>> GetUserNotificationsAsync(int userId)
        {
            return await _context.Notifications
                .Include(n => n.Query)
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        // Get notification by ID

        public async Task<Notification?> GetNotificationByIdAsync(int notificationId)
        {
            return await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId);
        }

        // Save changes

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
