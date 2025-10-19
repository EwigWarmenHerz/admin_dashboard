using System.Diagnostics;
using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.Domain.Services;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Filters;
using admin_dashboard_dotnet_backend.Utilities.Mappers;
using admin_dashboard_dotnet_backend.Utilities.Security;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.RestControllers;
[Route("api/auth")]
[ApiController]
public class AuthController(
    IUserService service, 
    IMapper userMappers, 
    ILogger<AuthController> logger,
    ActivitySource activitySource): ControllerBase {
    
    [HttpPost("login")]
    [ServiceFilter(typeof(ValidateNotNull))]
    public async Task<IActionResult> Login([FromBody] LoginDto login) {
        using var activity = activitySource.StartActivity("User Login");
        activity?.SetTag("operation", "login");
        logger.LogInformation("Login attempt for {Email}, TraceId: {TraceId}, SpanId: {SpanId}",
            login.Email,
            Activity.Current?.TraceId.ToString(),
            Activity.Current?.SpanId.ToString());
        return Ok(await service.Login(login));
    }
    
    [HttpPost("register")]
    [ServiceFilter(typeof(ValidateNotNull))]
    public async Task<IActionResult> Register([FromBody] CreateUserDto userDto) {
        using var activity = activitySource.StartActivity("User Register");
        activity?.SetTag("operation", "login");
        logger.LogInformation("Register attempt for {Email}, TraceId: {TraceId}, SpanId: {SpanId}",
            userDto.Email,
            Activity.Current?.TraceId.ToString(),
            Activity.Current?.SpanId.ToString());
        var userModel = userMappers.Map<UserModel>(userDto);
        await service.AddUser(userModel);
        return Ok();
    }
    
}