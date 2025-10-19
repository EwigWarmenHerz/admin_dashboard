using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;

public record ChangeUserRoleDto(string Email, int RoleId);