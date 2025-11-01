using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using admin_dashboard_dotnet_backend.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.Filters;

public class ValidateNotNull(ILogger<ValidateNotNull> logger): IActionFilter {
    
    public void OnActionExecuting(ActionExecutingContext context) {
        var dto = context.ActionArguments.Values.FirstOrDefault();
        logger.LogInformation($"Validating {dto?.GetType().Name}");
        if (dto == null) {
            context.Result = new BadRequestObjectResult("Body can't be null");
            return;
        }
        var nullProps = dto.GetType()
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.GetCustomAttributes(typeof(NotNullAttribute), true).Any())
                .Select(p => p.Name).ToList();
        if (nullProps.Count > 0) {
            context.Result = new BadRequestObjectResult(new { error = $"The following fields are required: {string.Join(", ", nullProps)}" });
            
        }
    }

    public void OnActionExecuted(ActionExecutedContext context) {
       
    }
}