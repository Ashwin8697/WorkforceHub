using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;

namespace WorkforceHub.Infrastructure.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(
            IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task AddLogAsync(
            string action,
            string entityName,
            string performedBy)
        {
            var log = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                PerformedBy = performedBy,
                ActionDate = DateTime.Now
            };

            await _auditLogRepository.AddAsync(log);
        }

        public async Task<IEnumerable<AuditLog>> GetAllLogsAsync()
        {
            return await _auditLogRepository.GetAllAsync();
        }
    }
}