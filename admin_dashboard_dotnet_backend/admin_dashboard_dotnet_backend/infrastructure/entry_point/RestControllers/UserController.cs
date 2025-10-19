using System.Security.Claims;
using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.Domain.Services;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace admin_dashboard_dotnet_backend.infrastructure.entry_point.RestControllers;
[Route("api/user")]
[ApiController]
public class UserController(IUserService userService): ControllerBase {

    [Authorize(Roles = "ADMIN, ROOT")]
    [HttpGet("by-email/{email}")]
    public async Task<IActionResult> GetByEmail(string email) {
        var adminEmail = User.FindFirst(ClaimTypes.Email)!.Value;
        await userService.FindUserbyEmail(adminEmail, email);
        return Ok();
    }
    
    [Authorize(Roles = "USER")]
    [HttpGet("")]
    public async Task<IActionResult> GetByEmailSel() {
        var email = User.FindFirst(ClaimTypes.Email)!.Value;
        await userService.FindUserbyEmail(email);
        return Ok();
    }
    
    [Authorize(Roles = "USER")]
    [HttpPut]
    public async Task<IActionResult> UpdateSelf([FromBody] CreateUserDto user) {
        var email = User.FindFirst(ClaimTypes.Email)!.Value;
        var newJwt = await userService.UpdateUser(email, user);
        return Ok(new {token = newJwt});
    }
    
    
    [Authorize(Roles = "ROOT")]
    [HttpPut("edit-role")]
    public async Task<IActionResult> EditUserRole(EditUserRolesDto editRoleDto) {
        var rootEmail = User.FindFirst(ClaimTypes.Email)!.Value;
        await userService.ChangeUserAuth(rootEmail, editRoleDto.Email, editRoleDto.Role);
        return Ok();
    }
    
    [Authorize(Roles = "USER")]
    [HttpDelete]
    public async Task<IActionResult> DeleteSelf() {
        var email = User.FindFirst(ClaimTypes.Email)!.Value;
        await userService.DeleteUser(email);
        return Ok();
    }
    
    [Authorize(Roles = "ADMIN, ROOT")]
    [HttpDelete("by-email/{email}")]
    public async Task<IActionResult> DeleteByEmail(string email) {
        await userService.DeleteUser(email);
        return Ok();
    }
    
}