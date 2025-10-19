namespace admin_dashboard_dotnet_backend.Domain.CustomExceptions;

public class BaseCustomException(int statusCode, string message) : Exception(message) {
    public int StatusCode { get; set; } = statusCode;
}