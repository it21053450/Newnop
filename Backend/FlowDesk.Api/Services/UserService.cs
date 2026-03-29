using AutoMapper;
using FlowDesk.Api.DTOs.Users;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Repositories;

namespace FlowDesk.Api.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponse>> GetAllAsync();
    Task<UserResponse> GetByIdAsync(Guid id);
    Task<UserResponse> PromoteToAdminAsync(Guid userId);
}

public class UserService(
    IUserRepository userRepo,
    IMapper mapper,
    ILogger<UserService> logger) : IUserService
{
    public async Task<IEnumerable<UserResponse>> GetAllAsync()
    {
        var users = await userRepo.GetAllAsync();
        return mapper.Map<IEnumerable<UserResponse>>(users);
    }

    public async Task<UserResponse> GetByIdAsync(Guid id)
    {
        var user = await userRepo.GetByIdAsync(id)
            ?? throw new NotFoundException($"User {id} not found.");
        return mapper.Map<UserResponse>(user);
    }

    public async Task<UserResponse> PromoteToAdminAsync(Guid userId)
    {
        var user = await userRepo.GetByIdAsync(userId)
            ?? throw new NotFoundException($"User {userId} not found.");

        if (user.Role == UserRole.Admin)
            throw new ConflictException("User is already an admin.");

        user.Role = UserRole.Admin;
        await userRepo.SaveChangesAsync();

        logger.LogInformation("User {UserId} promoted to Admin.", userId);
        return mapper.Map<UserResponse>(user);
    }
}
