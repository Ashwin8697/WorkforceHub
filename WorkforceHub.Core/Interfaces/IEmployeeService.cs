using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();

        Task<Employee?> GetEmployeeByIdAsync(int id);

        Task AddEmployeeAsync(Employee employee);

        Task UpdateEmployeeAsync(Employee employee);

        Task DeleteEmployeeAsync(int id);

        Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm);
    }
}