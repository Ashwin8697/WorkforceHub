using Microsoft.EntityFrameworkCore;
using WorkforceHub.Core.Entities;
using WorkforceHub.Core.Interfaces;
using WorkforceHub.Infrastructure.Data;

namespace WorkforceHub.Infrastructure.Repositories
{
    public class AuditLogRepository : IAuditLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditLog auditLog)
        {
            await _context.AuditLogs.AddAsync(auditLog);

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAllAsync()
        {
            return await _context.AuditLogs
                .OrderByDescending(x => x.ActionDate)
                .ToListAsync();
        }
    }
}