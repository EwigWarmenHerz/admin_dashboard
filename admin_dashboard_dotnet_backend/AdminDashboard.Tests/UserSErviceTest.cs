using admin_dashboard_dotnet_backend.Domain.CustomExceptions;
using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.Domain.Services;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using admin_dashboard_dotnet_backend.Utilities.Security;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace AdminDashboard.Tests;

public class UserServiceTests {
    private readonly Mock<IUserRepository> _repositoryMock;
    private readonly Mock<IPasswordUtilities> _passwordUtilsMock;
    private readonly Mock<IJwtUtilities> _jwtUtilsMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<UserService>> _loggerMock;
    private readonly UserService _service;

    public UserServiceTests() {
        _repositoryMock = new Mock<IUserRepository>();
        _passwordUtilsMock = new Mock<IPasswordUtilities>();
        _jwtUtilsMock = new Mock<IJwtUtilities>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<UserService>>();

        _service = new UserService(
            _repositoryMock.Object,
            _passwordUtilsMock.Object,
            _jwtUtilsMock.Object,
            _mapperMock.Object,
            _loggerMock.Object
        );
        
    }
    
    [Fact]
    public async Task Login_ShouldReturnToken_WhenCredentialsAreValid() {
        var loginDto = new LoginDto ("test@test.com", "1234");
        var userEntity = new User { Email = loginDto.Email, Password = "hashedPwd", RoleId = 1 };
        var userModel = new UserModel { Email = loginDto.Email, Role = RoleEnum.ADMIN };

        _repositoryMock.Setup(r => r.GetUserByEmailAsync(loginDto.Email))
            .ReturnsAsync(userEntity);
        _passwordUtilsMock
            .Setup(p => p.VerifyHashedPassword(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(true);
        _mapperMock.Setup(m => m.Map<User, UserModel>(userEntity))
            .Returns(userModel);
        _jwtUtilsMock.Setup(j => j.GenerateToken(userModel.Email, userModel.Role))
            .Returns("jwt-token");
        
        var token = await _service.Login(loginDto);
        
        token.Should().Be("jwt-token");
        _repositoryMock.Verify(r => r.GetUserByEmailAsync(loginDto.Email), Times.Once);
        _jwtUtilsMock.Verify(j => j.GenerateToken(userModel.Email, userModel.Role), Times.Once);
    }
    
    [Fact]
    public async Task Login_ShouldThrow_WhenPasswordIsIncorrect() {
        var loginDto = new LoginDto ("test@test.com", "1234");
        var userEntity = new User { Email = loginDto.Email, Password = "hashedPwd" };

        _repositoryMock.Setup(r => r.GetUserByEmailAsync(loginDto.Email))
            .ReturnsAsync(userEntity);
        _passwordUtilsMock.Setup(p => p.VerifyHashedPassword(userEntity.Password, loginDto.Password))
            .Returns(false);
        
        var act = async () => await _service.Login(loginDto);
        
        await act.Should().ThrowAsync<WrongPasswordException>()
            .WithMessage("Wrong password");
    }
    [Fact]
    public async Task Login_ShouldThrowUserNotFoundException_WhenUserDoesNotExist(){
        _repositoryMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);

        var loginDto = new LoginDto ("test@test.com", "1234");
        await Assert.ThrowsAsync<UserNotFoundException>(() => _service.Login(loginDto));
    }
    
    [Fact]
    public async Task FindUserByEmail_ShouldReturnUserModel_WhenUserExists() {
        var email = "user@test.com";
        var userEntity = new User { Email = email };
        var userModel = new UserModel { Email = email };

        _repositoryMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(userEntity);
        _mapperMock.Setup(m => m.Map<User, UserModel>(userEntity)).Returns(userModel);

        var result = await _service.findUserbyEmail(email);

        result.Email.Should().Be(email);
    }

    [Fact]
    public async Task FindUserByEmail_ShouldThrowUserNotFoundException_WhenUserMissing() {
        _repositoryMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        await Assert.ThrowsAsync<UserNotFoundException>(() => _service.findUserbyEmail("notfound@test.com"));
    }
    
    [Fact]
    public async Task AddUser_ShouldHashPassword_AndCallRepository() {
        var userModel = new UserModel { Email = "new@test.com", Password = "1234" };
        var userEntity = new User { Email = userModel.Email, Password = "hashedPwd" };

        _mapperMock.Setup(m => m.Map<UserModel, User>(userModel)).Returns(userEntity);
        _passwordUtilsMock.Setup(p => p.HashPassword(It.IsAny<string>())).Returns("hashedPwd");
        _repositoryMock.Setup(r => r.SaveUser(userEntity)).ReturnsAsync(true);

        var result = await _service.addUser(userModel);

        result.Should().BeTrue();
        _repositoryMock.Verify(r => r.SaveUser(It.IsAny<User>()), Times.Once);
    }
    
    [Fact]
    public async Task ChangeUserAuth_ShouldUpdateRole_WhenUserExists() {
        var email = "test@test.com";
        var userEntity = new User { Email = email, RoleId = 1 };

        _repositoryMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(userEntity);
        _repositoryMock.Setup(r => r.UpdateUser(It.IsAny<User>())).ReturnsAsync(true);

        var result = await _service.changeUserAuth(email, RoleEnum.ADMIN);

        result.Should().BeTrue();
        userEntity.RoleId.Should().Be((int)RoleEnum.ADMIN);
    }

    [Fact]
    public async Task ChangeUserAuth_ShouldThrowUserNotFoundException_WhenMissing() {
        _repositoryMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        await Assert.ThrowsAsync<UserNotFoundException>(() => _service.changeUserAuth("missing@test.com", RoleEnum.ADMIN));
    }
    
    [Fact]
    public async Task DeleteUser_ShouldCallDelete_WhenUserExists() {
        var email = "user@test.com";
        var userEntity = new User { Email = email };

        _repositoryMock.Setup(r => r.GetUserByEmailAsync(email)).ReturnsAsync(userEntity);
        _repositoryMock.Setup(r => r.DeleteUser(email)).ReturnsAsync(true);

        var result = await _service.deleteUser(email);

        result.Should().BeTrue();
        _repositoryMock.Verify(r => r.DeleteUser(email), Times.Once);
    }

    [Fact]
    public async Task DeleteUser_ShouldThrowUserNotFoundException_WhenMissing() {
        _repositoryMock.Setup(r => r.GetUserByEmailAsync(It.IsAny<string>())).ReturnsAsync((User?)null);
        await Assert.ThrowsAsync<UserNotFoundException>(() => _service.deleteUser("missing@test.com"));
    }
}