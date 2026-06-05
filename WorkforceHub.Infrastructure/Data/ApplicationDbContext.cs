using Microsoft.EntityFrameworkCore;
using WorkforceHub.Core.Entities;

namespace WorkforceHub.Infrastructure.Data
{
    /// <summary>
    /// Main database context for WorkforceHub.
    /// Responsible for mapping entities to database tables.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Employee> Employees { get; set; }

        public DbSet<Leave> Leaves { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }
    }
}