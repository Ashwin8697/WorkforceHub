using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Infrastructure.Services
{
    /// <summary>
    /// Service layer for Employee operations.
    /// Contains business logic and communicates with repository layer.
    /// Following Separation of Concerns and SOLID principles.
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        // Dependency Injection of repository
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        /// <summary>
        /// Retrieves all employees from database.
        /// </summary>
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllAsync();
        }

        /// <summary>
        /// Retrieves employee details by employee id.
        /// </summary>
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Adds a new employee.
        /// </summary>
        public async Task AddEmployeeAsync(Employee employee)
        {
            await _employeeRepository.AddAsync(employee);
        }

        /// <summary>
        /// Updates employee information.
        /// </summary>
        public async Task UpdateEmployeeAsync(Employee employee)
        {
            await _employeeRepository.UpdateAsync(employee);
        }

        /// <summary>
        /// Deletes employee by id.
        /// </summary>
        public async Task DeleteEmployeeAsync(int id)
        {
            await _employeeRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Search employees.
        /// </summary>
        public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm)
        {
            return await _employeeRepository.SearchAsync(searchTerm);
        }
    }
}