using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    /// <summary>
    /// Repository contract for Employee operations.
    /// Follows Dependency Inversion Principle (SOLID).
    /// </summary>
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task AddAsync(Employee employee);

        Task UpdateAsync(Employee employee);

        Task DeleteAsync(int id);

        Task<IEnumerable<Employee>> SearchAsync(string searchTerm);
    }
}