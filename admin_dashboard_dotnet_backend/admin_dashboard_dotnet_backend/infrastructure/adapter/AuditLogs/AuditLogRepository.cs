using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.config;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using Microsoft.EntityFrameworkCore;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.AuditLogs;

public class AuditLogRepository(StoreContext context, ILogger<AuditLogRepository>logger): IAuditLogRepository {
    public async Task<List<AuditLog>> GetAllAsync(int pageNumber, int pageSize) {
        logger.LogInformation("Getting all audit logs");
        return await context.AuditLogs
            .OrderBy(log => log.TimeStamp)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize).ToListAsync();
    }

    public async Task<bool> SaveAsync(AuditLog auditLog) {
        await context.AuditLogs.AddAsync(auditLog);
        var res = await context.SaveChangesAsync();
        return res > 0;
    }
}