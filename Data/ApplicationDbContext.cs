
using Employee.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database Tables
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Employee.API.Models.Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Query> Queries { get; set; }
        public DbSet<QueryMessage> QueryMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Role (One-to-Many)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department - Employee (One-to-Many)
            modelBuilder.Entity<Employee.API.Models.Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Employee (One-to-One, Optional)
            modelBuilder.Entity<Employee.API.Models.Employee>()
                .HasOne(e => e.User)
                .WithOne(u => u.Employee)
                .HasForeignKey<Employee.API.Models.Employee>(e => e.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // User - RefreshToken (One-to-Many)
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Query - Employee (One-to-Many)
            modelBuilder.Entity<Query>()
                .HasOne(q => q.Employee)
                .WithMany()
                .HasForeignKey(q => q.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Query - QueryMessage (One-to-Many)
            modelBuilder.Entity<QueryMessage>()
                .HasOne(qm => qm.Query)
                .WithMany(q => q.Messages)
                .HasForeignKey(qm => qm.QueryId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - QueryMessage (One-to-Many)
            modelBuilder.Entity<QueryMessage>()
                .HasOne(qm => qm.SenderUser)
                .WithMany()
                .HasForeignKey(qm => qm.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Notification (One-to-Many)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Query - Notification (One-to-Many, Optional)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Query)
                .WithMany(q => q.Notifications)
                .HasForeignKey(n => n.QueryId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique Email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Unique Department Name
            modelBuilder.Entity<Department>()
                .HasIndex(d => d.Name)
                .IsUnique();

            // Unique Employee UserId (Only when not NULL)
            modelBuilder.Entity<Employee.API.Models.Employee>()
                .HasIndex(e => e.UserId)
                .IsUnique()
                .HasFilter("\"UserId\" IS NOT NULL");

            // Refresh Token Indexes
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.TokenHash);

            modelBuilder.Entity<RefreshToken>()
                .HasIndex(rt => rt.UserId);

            // Query Indexes
            modelBuilder.Entity<Query>()
                .HasIndex(q => q.EmployeeId);

            modelBuilder.Entity<Query>()
                .HasIndex(q => q.Status);

            // QueryMessage Indexes
            modelBuilder.Entity<QueryMessage>()
                .HasIndex(qm => qm.QueryId);

            modelBuilder.Entity<QueryMessage>()
                .HasIndex(qm => qm.SenderUserId);

            // Notification Indexes
            modelBuilder.Entity<Notification>()
                .HasIndex(n => new { n.UserId, n.IsRead });

            modelBuilder.Entity<Notification>()
                .HasIndex(n => n.QueryId);

            // Query Configuration
            modelBuilder.Entity<Query>()
                .Property(q => q.Subject)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<Query>()
                .Property(q => q.Description)
                .HasMaxLength(1000)
                .IsRequired();

            modelBuilder.Entity<Query>()
                .Property(q => q.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Open")
                .IsRequired();

            modelBuilder.Entity<Query>()
                .Property(q => q.CreatedAt)
                .HasDefaultValueSql(
                    "CURRENT_TIMESTAMP");

            modelBuilder.Entity<Query>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Queries_Status",
                    "\"Status\" IN ('Open', 'InProgress', 'Resolved', 'Closed')"));

            // QueryMessage Configuration
            modelBuilder.Entity<QueryMessage>()
                .Property(qm => qm.Message)
                .HasMaxLength(2000)
                .IsRequired();

            modelBuilder.Entity<QueryMessage>()
                .Property(qm => qm.SentAt)
                .HasDefaultValueSql(
                    "CURRENT_TIMESTAMP");

            // Notification Configuration
            modelBuilder.Entity<Notification>()
                .Property(n => n.Title)
                .HasMaxLength(200)
                .IsRequired();

            modelBuilder.Entity<Notification>()
                .Property(n => n.Message)
                .HasMaxLength(500)
                .IsRequired();

            modelBuilder.Entity<Notification>()
                .Property(n => n.IsRead)
                .HasDefaultValue(false);

            modelBuilder.Entity<Notification>()
                .Property(n => n.CreatedAt)
                .HasDefaultValueSql(
                    "CURRENT_TIMESTAMP");

            // Salary Validation
            modelBuilder.Entity<Employee.API.Models.Employee>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Employees_Salary",
                    "\"Salary\" IS NULL OR \"Salary\" >= 0"));

            // Table Names
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");

            modelBuilder.Entity<Employee.API.Models.Employee>()
                .ToTable("Employees");

            modelBuilder.Entity<Department>().ToTable("Departments");
            modelBuilder.Entity<RefreshToken>().ToTable("RefreshTokens");
            modelBuilder.Entity<Query>().ToTable("Queries");
            modelBuilder.Entity<QueryMessage>().ToTable("QueryMessages");
            modelBuilder.Entity<Notification>().ToTable("Notifications");
        }
    }
}
