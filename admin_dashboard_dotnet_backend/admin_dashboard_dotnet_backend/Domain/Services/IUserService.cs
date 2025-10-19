using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;

namespace admin_dashboard_dotnet_backend.Domain.Services;

public interface IUserService {
    Task<string> Login(LoginDto login);
    Task<UserModel> FindUserbyEmail(string email);
    Task<UserModel> FindUserbyEmail(string adminEmail, string email);
    Task<bool> AddUser(UserModel user);
    Task<string> UpdateUser(string selfEmail, CreateUserDto user);
    Task<bool> ChangeUserAuth(string adminEmail, string email, RoleEnum role);
    Task<bool> DeleteUser(string email);
    
}