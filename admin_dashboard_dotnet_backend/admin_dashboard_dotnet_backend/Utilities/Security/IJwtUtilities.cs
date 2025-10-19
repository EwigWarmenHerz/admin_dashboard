using admin_dashboard_dotnet_backend.Domain.Models;

namespace admin_dashboard_dotnet_backend.Utilities.Security;

public interface IJwtUtilities {
    string GenerateToken(string email, RoleEnum roleName);
}