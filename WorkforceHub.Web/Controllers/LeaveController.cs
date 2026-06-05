using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Web.Controllers
{
    //[Authorize]
    public class LeaveController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly IAuditLogService _auditLogService;

        // Dependency Injection
        public LeaveController(
            ILeaveService leaveService,
            IAuditLogService auditLogService)
        {
            _leaveService = leaveService;
            _auditLogService = auditLogService;
        }

        // Display leave list
        public async Task<IActionResult> Index()
        {
            var leaves = await _leaveService.GetAllLeavesAsync();

            return View(leaves);
        }

        // Load leave creation page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Save leave request
        [HttpPost]
        public async Task<IActionResult> Create(Leave leave)
        {
            leave.AppliedDate = DateTime.Now;
            leave.Status = "Pending";

            await _leaveService.AddLeaveAsync(leave);

            await _auditLogService.AddLogAsync(
                "Leave Applied",
                "Leave",
                "Employee");

            return RedirectToAction(nameof(Index));
        }

        // Load edit page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var leave = await _leaveService.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return NotFound();
            }

            return View(leave);
        }

        // Update leave
        [HttpPost]
        public async Task<IActionResult> Edit(Leave leave)
        {
            await _leaveService.UpdateLeaveAsync(leave);

            return RedirectToAction(nameof(Index));
        }

        // Delete leave
        public async Task<IActionResult> Delete(int id)
        {
            await _leaveService.DeleteLeaveAsync(id);

            return RedirectToAction(nameof(Index));
        }

        // HR Manager only
        [Authorize(Roles = "HR Manager")]
        public async Task<IActionResult> Approve(int id)
        {
            var leave = await _leaveService.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return NotFound();
            }

            leave.Status = "Approved";

            await _leaveService.UpdateLeaveAsync(leave);

            await _auditLogService.AddLogAsync(
                "Leave Approved",
                "Leave",
                "HR Manager");

            return RedirectToAction(nameof(Index));
        }

        // HR Manager only
        [Authorize(Roles = "HR Manager")]
        public async Task<IActionResult> Reject(int id)
        {
            var leave = await _leaveService.GetLeaveByIdAsync(id);

            if (leave == null)
            {
                return NotFound();
            }

            leave.Status = "Rejected";

            await _leaveService.UpdateLeaveAsync(leave);

            await _auditLogService.AddLogAsync(
                "Leave Rejected",
                "Leave",
                "HR Manager");

            return RedirectToAction(nameof(Index));
        }
    }
}