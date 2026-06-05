using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface IDepartmentRepository
    {
        // Get all departments
        Task<IEnumerable<Department>> GetAllAsync();

        // Get department by id
        Task<Department?> GetByIdAsync(int id);

        // Add new department
        Task AddAsync(Department department);

        // Update existing department
        Task UpdateAsync(Department department);

        // Delete department
        Task DeleteAsync(int id);
    }
}