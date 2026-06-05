using Microsoft.EntityFrameworkCore;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Data;

namespace WorkforceHub.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all departments
        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.ToListAsync();
        }

        // Get department by id
        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == id);
        }

        // Add department
        public async Task AddAsync(Department department)
        {
            await _context.Departments.AddAsync(department);

            await _context.SaveChangesAsync();
        }

        // Update department
        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);

            await _context.SaveChangesAsync();
        }

        // Delete department
        public async Task DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);

            if (department != null)
            {
                _context.Departments.Remove(department);

                await _context.SaveChangesAsync();
            }
        }
    }
}