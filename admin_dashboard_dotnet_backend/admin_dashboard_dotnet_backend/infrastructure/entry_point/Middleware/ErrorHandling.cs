using System.Net;
using System.Text.Json;
using admin_dashboard_dotnet_backend.Domain.CustomExceptions;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Middleware;

public class ErrorHandling(RequestDelegate next, ILogger<ErrorHandling> logger) {
    public async Task InvokeAsync(HttpContext context) {
        try {
            await next(context);
        }catch(BaseCustomException e) {
            logger.LogWarning(e, "Handled HTTP exception: {Message}", e.Message);
            await HandleHtt(context, e);
        }
    }

    private static async Task HandleHtt(HttpContext context, BaseCustomException e) {
       context.Response.ContentType = "application/json";
       context.Response.StatusCode = e.StatusCode;
       var errorResponseBody = new {error = e.Message};
       var result = JsonSerializer.Serialize(errorResponseBody);
       await context.Response.WriteAsync(result);
    }
    private static async Task HandleUnknownExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var result = JsonSerializer.Serialize(new
        {
            error = "An unexpected error occurred.",
            details = ex.Message
        });

        await context.Response.WriteAsync(result);
    }
}