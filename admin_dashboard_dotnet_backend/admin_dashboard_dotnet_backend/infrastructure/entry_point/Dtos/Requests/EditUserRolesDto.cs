using admin_dashboard_dotnet_backend.Domain.Models;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;

public record EditUserRolesDto(string Email, RoleEnum Role);