using Microsoft.AspNetCore.Mvc;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace WorkforceHub.Web.Controllers
{

    
    public class DashboardController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly ILeaveService _leaveService;

        public DashboardController(
            IEmployeeService employeeService,
            IDepartmentService departmentService,
            ILeaveService leaveService)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _leaveService = leaveService;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _employeeService.GetAllEmployeesAsync();
            var departments = await _departmentService.GetAllDepartmentsAsync();
            var leaves = await _leaveService.GetAllLeavesAsync();

            var model = new DashboardViewModel
            {
                TotalEmployees = employees.Count(),
                TotalDepartments = departments.Count(),
                TotalLeaves = leaves.Count(),
                PendingLeaves = leaves.Count(x => x.Status == "Pending")
            };

            return View(model);
        }
    }
}