using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.config;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.entities;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace AdminDashboard.Tests;

public class UserRepositoryTests {
    private readonly DbContextOptions<StoreContext> _options = new DbContextOptionsBuilder<StoreContext>()
        .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
        .Options;
    private readonly Mock<ILogger<UserRepository>> _loggerMock = new();

    [Fact]
    public async Task GetUserByEmailAsync_ShouldReturnUser_WhenUserExists() {
        await using var context = new StoreContext(_options);
        var user = new User { Username = "test", Email = "test@example.com", Password = "p" };
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        var repository = new UserRepository(context, _loggerMock.Object);
        
        var result = await repository.GetUserByEmailAsync("test@example.com");
        
        Assert.NotNull(result);
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task GetUserByEmailAsync_ShouldReturnNull_WhenUserDoesNotExist() {
        await using var context = new StoreContext(_options);
        var repository = new UserRepository(context, _loggerMock.Object);

        var result = await repository.GetUserByEmailAsync("notfound@example.com");

        Assert.Null(result);
    }

    [Fact]
    public async Task SaveUser_ShouldAddUserAndReturnTrue() {
        await using var context = new StoreContext(_options);
        var repository = new UserRepository(context, _loggerMock.Object);

        var user = new User { Username = "test", Email = "delete@example.com", Password = "p" };

        var result = await repository.SaveUser(user);

        Assert.True(result);
        Assert.Single(context.Users);
    }

    [Fact]
    public async Task SaveUser_ShouldReturnFalse_WhenExceptionIsThrown(){
       
        var options = new DbContextOptionsBuilder<StoreContext>()
            .UseInMemoryDatabase("SaveUser_ShouldReturnFalse_WhenExceptionIsThrown")
            .Options;

        var loggerMock = new Mock<ILogger<UserRepository>>();
        var context = new StoreContext(options);
        var repository = new UserRepository(context, loggerMock.Object);
        context.Dispose();
        var result = await repository.SaveUser(new User { Email = "err@example.com" });
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateUser_ShouldUpdateAndReturnTrue() {
        await using var context = new StoreContext(_options);
        var user = new User { Username = "test", Email = "delete@example.com", Password = "p" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        user.Password = "new";
        var repository = new UserRepository(context, _loggerMock.Object);

        var result = await repository.UpdateUser(user);

        Assert.True(result);
        Assert.Equal("new", context.Users.FirstAsync().Result.Password);
    }

    [Fact]
    public async Task DeleteUser_ShouldRemoveUser_WhenExists() {
        await using var context = new StoreContext(_options);
        var user = new User { Username = "test", Email = "delete@example.com", Password = "p" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var repository = new UserRepository(context, _loggerMock.Object);

        var result = await repository.DeleteUser("delete@example.com");

        Assert.True(result);
        Assert.Empty(context.Users);
    }

    [Fact]
    public async Task DeleteUser_ShouldReturnFalse_WhenUserNotFound() {
        await using var context = new StoreContext(_options);
        var repository = new UserRepository(context, _loggerMock.Object);

        var result = await repository.DeleteUser("notfound@example.com");

        Assert.False(result);
    }
}