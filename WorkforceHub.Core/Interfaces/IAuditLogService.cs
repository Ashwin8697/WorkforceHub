using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface IAuditLogService
    {
        Task AddLogAsync(
            string action,
            string entityName,
            string performedBy);

        Task<IEnumerable<AuditLog>> GetAllLogsAsync();
    }
}