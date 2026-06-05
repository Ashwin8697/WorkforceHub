namespace WorkforceHub.Core.Entities
{
    // Tracks important actions performed in the system.
    // Useful for auditing and monitoring.
    public class AuditLog
    {
        public int AuditLogId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string EntityName { get; set; } = string.Empty;

        public string PerformedBy { get; set; } = string.Empty;

        public DateTime ActionDate { get; set; }
    }
}