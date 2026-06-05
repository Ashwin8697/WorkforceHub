using Microsoft.AspNetCore.Mvc;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IAuditLogService _auditLogService;

        // Dependency Injection
        public EmployeeController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            IAuditLogService auditLogService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _auditLogService = auditLogService;
        }

        // Display employee list
        public async Task<IActionResult> Index(string searchTerm)
        {
            IEnumerable<Employee> employees;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                employees = await _employeeService.SearchEmployeesAsync(searchTerm);
            }
            else
            {
                employees = await _employeeService.GetAllEmployeesAsync();
            }

            ViewBag.SearchTerm = searchTerm;

            return View(employees);
        }

        // Load employee creation page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();

            ViewBag.Departments = departments;

            return View();
        }

        // Save employee into database
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            await _employeeService.AddEmployeeAsync(employee);

            await _auditLogService.AddLogAsync(
                "Employee Added",
                "Employee",
                "Admin");

            return RedirectToAction(nameof(Index));
        }

        // Load employee edit page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetEmployeeByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            var departments = await _departmentService.GetAllDepartmentsAsync();

            ViewBag.Departments = departments;

            return View(employee);
        }

        // Update employee data
        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            await _employeeService.UpdateEmployeeAsync(employee);

            await _auditLogService.AddLogAsync(
                "Employee Updated",
                "Employee",
                "Admin");

            return RedirectToAction(nameof(Index));
        }

        // Delete employee
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            await _employeeService.DeleteEmployeeAsync(id);

            return RedirectToAction(nameof(Index));
        }
    }
}