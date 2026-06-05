using Microsoft.EntityFrameworkCore;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Data;

namespace WorkforceHub.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Employee entity.
    /// Handles database operations using EF Core.
    /// </summary>
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;

        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.Department)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Employee>> SearchAsync(string searchTerm)
        {
            return await _context.Employees
                .Include(e => e.Department)
                .Where(e =>
                    e.FirstName.Contains(searchTerm) ||
                    e.LastName.Contains(searchTerm) ||
                    e.EmployeeCode.Contains(searchTerm) ||
                    e.Email.Contains(searchTerm))
                .ToListAsync();
        }
    }
}