using WorkforceHub.Core.Entities;

namespace WorkforceHub.Core.Interfaces
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLog auditLog);

        Task<IEnumerable<AuditLog>> GetAllAsync();
    }
}