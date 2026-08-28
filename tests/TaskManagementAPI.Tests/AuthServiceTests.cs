using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs.Auth;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Tests;

public class AuthServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static IConfiguration CreateConfig()
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "unit-test-signing-key-not-for-production-use-only",
            ["Jwt:Issuer"] = "TaskManagementAPI.Tests",
            ["Jwt:Audience"] = "TaskManagementAPI.Tests"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    [Fact]
    public async Task RegisterAsync_ShouldReturnToken_WhenEmailIsNew()
    {
        // Arrange
        var service = new AuthService(CreateContext(), CreateConfig());
        var request = new RegisterRequest(
            FullName: "Fernando Sanchez",
            Email: "fernando@example.com",
            Password: "S3curePassword!");

        // Act
        var result = await service.RegisterAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal("fernando@example.com", result.Email);
    }

    [Fact]
    public async Task RegisterAsync_ShouldThrow_WhenEmailAlreadyRegistered()
    {
        // Arrange
        var context = CreateContext();
        var service = new AuthService(context, CreateConfig());
        var request = new RegisterRequest("Fernando Sanchez", "dup@example.com", "S3curePassword!");
        await service.RegisterAsync(request);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.RegisterAsync(request with { FullName = "Someone Else" }));
    }

    [Fact]
    public async Task LoginAsync_ShouldReturnToken_WhenCredentialsAreValid()
    {
        // Arrange
        var context = CreateContext();
        var service = new AuthService(context, CreateConfig());
        var registerRequest = new RegisterRequest("Fernando Sanchez", "login@example.com", "S3curePassword!");
        await service.RegisterAsync(registerRequest);

        // Act
        var result = await service.LoginAsync(new LoginRequest("login@example.com", "S3curePassword!"));

        // Assert
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenPasswordIsWrong()
    {
        // Arrange
        var context = CreateContext();
        var service = new AuthService(context, CreateConfig());
        await service.RegisterAsync(new RegisterRequest("Fernando Sanchez", "wrongpass@example.com", "S3curePassword!"));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginRequest("wrongpass@example.com", "not-the-password")));
    }

    [Fact]
    public async Task LoginAsync_ShouldThrow_WhenEmailDoesNotExist()
    {
        // Arrange
        var service = new AuthService(CreateContext(), CreateConfig());

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.LoginAsync(new LoginRequest("nobody@example.com", "whatever")));
    }
}
