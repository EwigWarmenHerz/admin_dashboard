namespace admin_dashboard_dotnet_backend.Domain.Models;

public class UserModel {
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public RoleEnum Role { get; set; }
}