using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using Microsoft.EntityFrameworkCore;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg.config;

public class StoreContext: DbContext {
    public StoreContext(DbContextOptions<StoreContext> options) : base(options) {}
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>()
            .HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId);
        
        modelBuilder.Entity<AuditLog>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId);
    }
}