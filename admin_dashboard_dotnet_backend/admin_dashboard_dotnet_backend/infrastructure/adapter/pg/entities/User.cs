namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

public class User {
    public long Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}