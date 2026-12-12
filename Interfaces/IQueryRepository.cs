
using Employee.API.Models;

namespace Employee.API.Interfaces
{
    public interface IQueryRepository
    {
        // Queries

        Task<List<Query>> GetAllQueriesAsync();

        Task<List<Query>> GetEmployeeQueriesAsync(int employeeId);

        Task<Query?> GetByIdAsync(int queryId);

        Task AddQueryAsync(Query query);

        Task UpdateQueryAsync(Query query);


        // Messages

        Task AddMessageAsync(QueryMessage message);

        Task<List<QueryMessage>> GetMessagesAsync(int queryId);


        // Users

        Task<User?> GetUserByIdAsync(int userId);

        Task<List<User>> GetUsersByRoleNamesAsync(List<string> roleNames);


        // Notifications

        Task AddNotificationAsync(Notification notification);

        Task<List<Notification>> GetUserNotificationsAsync(int userId);

        Task<Notification?> GetNotificationByIdAsync(int notificationId);


        // Save

        Task SaveChangesAsync();
    }
}
