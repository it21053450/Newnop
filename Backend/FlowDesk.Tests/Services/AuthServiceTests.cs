using FlowDesk.Api.DTOs.Auth;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Repositories;
using FlowDesk.Api.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace FlowDesk.Tests.Services;

public class AuthServiceTests
{
    private readonly IConfiguration _config;

    public AuthServiceTests()
    {
        var settings = new Dictionary<string, string?>
        {
            { "Jwt:Key",         "TestSuperSecretKey-32CharsOrMoreRequired!" },
            { "Jwt:Issuer",      "TestIssuer" },
            { "Jwt:Audience",    "TestAudience" },
            { "Jwt:ExpiryHours", "1" }
        };
        _config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }

    private AuthService CreateService(string dbName)
    {
        var db   = TestDbContextFactory.Create(dbName);
        var repo = new UserRepository(db);
        return new AuthService(repo, _config, NullLogger<AuthService>.Instance);
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsToken()
    {
        var svc    = CreateService(nameof(Register_WithValidData_ReturnsToken));
        var result = await svc.RegisterAsync(new RegisterRequest { Name = "Alice", Email = "alice@example.com", Password = "password123" });
        result.Token.Should().NotBeNullOrEmpty();
        result.Email.Should().Be("alice@example.com");
        result.Role.Should().Be(nameof(UserRole.Member));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsConflictException()
    {
        var svc = CreateService(nameof(Register_DuplicateEmail_ThrowsConflictException));
        await svc.RegisterAsync(new RegisterRequest { Name = "Alice", Email = "alice@example.com", Password = "password123" });
        var act = () => svc.RegisterAsync(new RegisterRequest { Name = "Alice2", Email = "alice@example.com", Password = "pass456" });
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Login_WithCorrectCredentials_ReturnsToken()
    {
        var svc = CreateService(nameof(Login_WithCorrectCredentials_ReturnsToken));
        await svc.RegisterAsync(new RegisterRequest { Name = "Bob", Email = "bob@example.com", Password = "secret" });
        var result = await svc.LoginAsync(new LoginRequest { Email = "bob@example.com", Password = "secret" });
        result.Token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_WithWrongPassword_ThrowsUnauthorizedException()
    {
        var svc = CreateService(nameof(Login_WithWrongPassword_ThrowsUnauthorizedException));
        await svc.RegisterAsync(new RegisterRequest { Name = "Carol", Email = "carol@example.com", Password = "rightpassword" });
        var act = () => svc.LoginAsync(new LoginRequest { Email = "carol@example.com", Password = "wrongpassword" });
        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Login_WithNonexistentEmail_ThrowsUnauthorizedException()
    {
        var svc = CreateService(nameof(Login_WithNonexistentEmail_ThrowsUnauthorizedException));
        var act = () => svc.LoginAsync(new LoginRequest { Email = "nobody@example.com", Password = "any" });
        await act.Should().ThrowAsync<UnauthorizedException>();
    }
}
