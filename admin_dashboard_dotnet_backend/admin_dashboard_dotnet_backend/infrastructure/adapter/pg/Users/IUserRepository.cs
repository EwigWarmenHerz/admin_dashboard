using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

namespace admin_dashboard_dotnet_backend.infrastructure.adapter.pg;

public interface IUserRepository {
    Task<User?> GetUserByEmailAsync(string email);
    Task<bool>SaveUser(User user);
    Task<bool>UpdateUser(User user);
    Task<bool>DeleteUser(string  userEmail);
}