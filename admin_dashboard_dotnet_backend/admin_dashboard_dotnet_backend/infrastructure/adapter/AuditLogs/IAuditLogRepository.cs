using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.AuditLogs;

public interface IAuditLogRepository {
    Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize);
    Task<bool> SaveAsync(AuditLog auditLog);
}