namespace admin_dashboard_dotnet_backend.Domain.CustomExceptions;

public class WrongPasswordException(int statusCode, string message): BaseCustomException(statusCode, message) {
    
}