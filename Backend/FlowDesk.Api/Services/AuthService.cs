using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FlowDesk.Api.DTOs.Auth;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace FlowDesk.Api.Services;

public class AuthService(
    IUserRepository userRepo,
    IConfiguration config,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        logger.LogInformation("Registration attempt for email: {Email}", request.Email);

        if (await userRepo.EmailExistsAsync(request.Email))
            throw new ConflictException("A user with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = request.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Member
        };

        await userRepo.AddAsync(user);
        await userRepo.SaveChangesAsync();

        logger.LogInformation("User {UserId} ({Email}) registered successfully.", user.Id, user.Email);
        return GenerateToken(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        logger.LogInformation("Login attempt for email: {Email}", request.Email);

        var user = await userRepo.GetByEmailAsync(request.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
            throw new UnauthorizedException("Invalid email or password.");
        }

        logger.LogInformation("User {UserId} logged in successfully.", user.Id);
        return GenerateToken(user);
    }

    private AuthResponse GenerateToken(User user)
    {
        var jwtConfig = config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfig["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(double.Parse(jwtConfig["ExpiryHours"] ?? "24"));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Name),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtConfig["Issuer"],
            audience: jwtConfig["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new AuthResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Email = user.Email,
            Name = user.Name,
            Role = user.Role.ToString(),
            ExpiresAt = expires
        };
    }
}
