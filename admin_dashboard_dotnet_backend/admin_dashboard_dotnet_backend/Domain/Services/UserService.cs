using System.Diagnostics;
using admin_dashboard_dotnet_backend.Domain.Cosntants;
using admin_dashboard_dotnet_backend.Domain.CustomExceptions;
using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.infrastructure.adapter.AuditLogs;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using admin_dashboard_dotnet_backend.Utilities.Security;
using AutoMapper;

namespace admin_dashboard_dotnet_backend.Domain.Services;

public class UserService(
    IUserRepository userRepository,
    IAuditLogRepository  auditLogRepository,
    IPasswordUtilities passwordUtilities, 
    IJwtUtilities jwtUtilities,
    IMapper userMapper,
    ILogger<UserService> logger) : IUserService{
    public async Task<string> Login(LoginDto login) {
        var user = await userRepository.GetUserByEmailAsync(login.Email);
        if (user == null) {
            throw new UserNotFoundException(404,"User not found");
        }
        
        if (!passwordUtilities.VerifyHashedPassword(user.Password, login.Password)) {
            throw new WrongPasswordException(400, "Wrong password");
        }
        var userModel = userMapper.Map<User, UserModel>(user);
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            User = user,
            TimeStamp = DateTime.Now,
            Action = StringConstants.LOGIN,
            Details = $"User with email: {user.Email} logged in successfully"
        };
        await auditLogRepository.SaveAsync(successAudit);
        return jwtUtilities.GenerateToken(userModel.Email, userModel.Role) ;
    }
    
    public async Task<UserModel> FindUserbyEmail(string email) {
        var user = await userRepository.GetUserByEmailAsync(email);
        if (user == null) {
            logger.LogWarning("Logging attempt for {Email} Failed. User not found. TraceId: {TraceId}, SpanId: {SpanId}",
                email,
                Activity.Current?.TraceId.ToString(),
                Activity.Current?.SpanId.ToString());
            throw new UserNotFoundException(404,"User not found");
        }
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            User = user,
            TimeStamp = DateTime.Now,
            Action = StringConstants.FIND_BY_EMAIL,
            Details = $"User with email: {user.Email} retrieved own information successfully"
        };
        await auditLogRepository.SaveAsync(successAudit);
        return userMapper.Map<User, UserModel>(user);
    }

    public async Task<UserModel> FindUserbyEmail(string adminEmail, string email) {
        var user = await userRepository.GetUserByEmailAsync(email);
        if (user == null) {
            logger.LogWarning("User with email {Email} not found. TraceId: {TraceId}, SpanId: {SpanId}",
                email,
                Activity.Current?.TraceId.ToString(),
                Activity.Current?.SpanId.ToString());
            throw new UserNotFoundException(404,"User not found");
        }
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            User = user,
            TimeStamp = DateTime.Now,
            Action = StringConstants.FIND_BY_EMAIL,
            Details = $"Employee with email: {adminEmail} retrieved information of user with email {email} successfully"
        };
        await auditLogRepository.SaveAsync(successAudit);
        return userMapper.Map<User, UserModel>(user);
    }

    public async Task<bool> AddUser(UserModel user) {
        var userEntity = userMapper.Map<UserModel, User>(user);
        userEntity.Password = passwordUtilities.HashPassword(userEntity.Password);
        await userRepository.SaveUser(userEntity);
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            User = userEntity,
            UserId = userEntity.Id,
            TimeStamp = DateTime.Now,
            Action = StringConstants.FIND_BY_EMAIL,
            Details = $"User with email: {userEntity.Email} saved successfully"
        };
        await auditLogRepository.SaveAsync(successAudit);
        return true;
    }

    public async Task<string> UpdateUser(string selfEmail, CreateUserDto createUserDto) {
        var user = await userRepository.GetUserByEmailAsync(selfEmail);
        if (user == null) {
            throw new UserNotFoundException(404,"User not found");
        }
        user.Password = passwordUtilities.HashPassword(createUserDto.Password);
        user.Email = createUserDto.Email;
        user.Username =  createUserDto.Username;
        await userRepository.SaveUser(user);
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            User = user,
            UserId = user.Id,
            TimeStamp = DateTime.Now,
            Action = StringConstants.CHANGE_ROLES,
            Details = $"User with email: {user.Email} updated to self"
        };
        await auditLogRepository.SaveAsync(successAudit);
        var userModel = userMapper.Map<User, UserModel>(user);
        return  jwtUtilities.GenerateToken(userModel.Email, userModel.Role);
    }

    public async Task<bool> ChangeUserAuth(string adminEmail, string email, RoleEnum role) {
        var user = await userRepository.GetUserByEmailAsync(email);
        if (user == null) {
            throw new UserNotFoundException(404,"User not found");
        }  
        user.RoleId = (int) role;
        await userRepository.UpdateUser(user);
        var successAudit = new AuditLog {
            Id = Guid.NewGuid(),
            User = user,
            UserId = user.Id,
            TimeStamp = DateTime.Now,
            Action = StringConstants.CHANGE_ROLES,
            Details = $"User with email: {user.Email} role changed from {user.Role.Name}to {role.ToString()} by {adminEmail}"
        };
        await auditLogRepository.SaveAsync(successAudit);
        return true;
    }

    public async Task<bool> DeleteUser(string email) {
        var userEntity = await userRepository.GetUserByEmailAsync(email);
        if (userEntity != null) {
            await userRepository.DeleteUser(email);
            var successAudit = new AuditLog {
                Id = Guid.NewGuid(),
                UserId = userEntity.Id,
                User = userEntity,
                TimeStamp = DateTime.Now,
                Action = StringConstants.DELETE_USER,
                Details = $"User with email: {userEntity.Email} deleted successfully"
            };
            await auditLogRepository.SaveAsync(successAudit);
            return true;
        }
        logger.LogWarning("Logging attempt for {Email} Failed. User not found. TraceId: {TraceId}, SpanId: {SpanId}",
            email,
            Activity.Current?.TraceId.ToString(),
            Activity.Current?.SpanId.ToString());
        throw new UserNotFoundException(404,"User not found");
    }
}