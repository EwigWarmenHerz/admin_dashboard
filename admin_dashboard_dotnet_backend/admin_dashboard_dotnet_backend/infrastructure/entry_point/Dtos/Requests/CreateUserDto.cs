namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;

public record CreateUserDto(
    string Username,
    string Email,
    string Password);