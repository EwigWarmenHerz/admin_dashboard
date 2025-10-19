using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos.Responses;

public record UserResponseDto(long Id, 
    string Email, 
    string Username, 
    Role Role);