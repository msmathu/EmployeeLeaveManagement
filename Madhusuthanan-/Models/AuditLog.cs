namespace Madhusuthanan_.Models
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public string Entity { get; set; } = "";
        public int EntityId { get; set; }
        public string Action { get; set; } = "";
        public int PerformedBy { get; set; }
        public DateTime PerformedOn { get; set; }
        public string? Details { get; set; }
    }
}
