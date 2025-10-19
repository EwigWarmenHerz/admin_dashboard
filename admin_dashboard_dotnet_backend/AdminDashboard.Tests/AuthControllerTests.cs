using System.Diagnostics;
using admin_dashboard_dotnet_backend.Domain.Models;
using admin_dashboard_dotnet_backend.Domain.Services;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Dtos;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.RestControllers;
using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace AdminDashboard.Tests;

public class AuthControllerTests {
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ILogger<AuthController>> _loggerMock;
    private readonly ActivitySource _activitySource;
    private readonly AuthController _controller;

    public AuthControllerTests() {
        _userServiceMock = new Mock<IUserService>();
        _mapperMock = new Mock<IMapper>();
        _loggerMock = new Mock<ILogger<AuthController>>();
        _activitySource = new ActivitySource("TestActivitySource");

        _controller = new AuthController(
            _userServiceMock.Object,
            _mapperMock.Object,
            _loggerMock.Object,
            _activitySource
        );
    }
    
    [Fact]
    public async Task Login_ShouldReturnOk_andToken() {
        var loginDto = new LoginDto ("test@test.com", "1234");

        _userServiceMock
            .Setup(s => s.Login(loginDto))
            .ReturnsAsync("token");

       
        var result = await _controller.Login(loginDto);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().Be("token");

        _userServiceMock.Verify(s => s.Login(loginDto), Times.Once);
    }

    [Fact]
    public async Task Register_ShouldCallAddUser_AndReturnOk() {
        // Arrange
        var createUserDto = new CreateUserDto( "test","new@test.com", "abcd" );
        var mappedUser = new UserModel { Email = createUserDto.Email };

        _mapperMock.Setup(m => m.Map<UserModel>(createUserDto))
            .Returns(mappedUser);

        _userServiceMock.Setup(s => s.addUser(mappedUser))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Register(createUserDto);

        // Assert
        result.Should().BeOfType<OkResult>();
        _mapperMock.Verify(m => m.Map<UserModel>(createUserDto), Times.Once);
        _userServiceMock.Verify(s => s.addUser(mappedUser), Times.Once);
    }
    
}
