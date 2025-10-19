namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

public class AuditLog {
    public Guid Id { get; set; }
    public long? UserId { get; set; }
    public User? User { get; set; }
    public string Action { get; set; }
    public DateTime TimeStamp { get; set; }
    public string? Details { get; set; }
}