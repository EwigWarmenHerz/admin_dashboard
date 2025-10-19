namespace admin_dashboard_dotnet_backend.Domain.Models;

public class UserModel {
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public RoleEnum Role { get; set; }
}