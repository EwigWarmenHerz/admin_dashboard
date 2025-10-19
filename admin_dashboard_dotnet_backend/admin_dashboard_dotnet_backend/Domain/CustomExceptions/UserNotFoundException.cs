namespace admin_dashboard_dotnet_backend.Domain.CustomExceptions;

public class UserNotFoundException(int statusCode, string message): BaseCustomException(statusCode, message) {
    
}