
using Employee.API.Data;
using Employee.API.Interfaces;
using Employee.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Repositories
{
    public class UserManagementRepository : IUserManagementRepository
    {
        private readonly ApplicationDbContext _context;

        public UserManagementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all registered users
        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        // Get users by role
        public async Task<List<User>> GetUsersByRoleAsync(string roleName)
        {
            return await _context.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .Where(u => u.Role != null &&
                            u.Role.Name == roleName)
                .OrderBy(u => u.Id)
                .ToListAsync();
        }

        // Get user by ID
        // RefreshTokens are included for revoking active sessions
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        // Check duplicate email
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }

        // Check whether role exists
        public async Task<bool> RoleExistsAsync(string roleName)
        {
            return await _context.Roles
                .AnyAsync(r => r.Name == roleName);
        }

        // Get role by name
        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == roleName);
        }

        // Add new user
        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        // Save database changes
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
