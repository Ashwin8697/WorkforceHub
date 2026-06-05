using Microsoft.AspNetCore.Mvc;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Web.Controllers
{
    public class AuditLogController : Controller
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(
            IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _auditLogService.GetAllLogsAsync();

            return View(logs);
        }
    }
}