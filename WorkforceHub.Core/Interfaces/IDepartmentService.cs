using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface IDepartmentService
    {
        // Get all departments
        Task<IEnumerable<Department>> GetAllDepartmentsAsync();

        // Get department by id
        Task<Department?> GetDepartmentByIdAsync(int id);

        // Add new department
        Task AddDepartmentAsync(Department department);

        // Update department
        Task UpdateDepartmentAsync(Department department);

        // Delete department
        Task DeleteDepartmentAsync(int id);
    }
}