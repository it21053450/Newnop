using System.Security.Claims;
using FlowDesk.Api.DTOs.Common;
using FlowDesk.Api.DTOs.Users;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowDesk.Api.Controllers;

/// <summary>User management endpoints. Listing is open to all authenticated users; admin promotion is Admin-only.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IUserService userService) : ControllerBase
{
    /// <summary>List all users. Useful for picking assignees when creating tasks.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserResponse>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var result = await userService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<UserResponse>>.Ok(result));
    }

    /// <summary>Get a specific user by ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await userService.GetByIdAsync(id);
        return Ok(ApiResponse<UserResponse>.Ok(result));
    }

    /// <summary>Get the currently authenticated user's profile.</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
    public async Task<IActionResult> GetMe()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User identity not found."));
        var result = await userService.GetByIdAsync(userId);
        return Ok(ApiResponse<UserResponse>.Ok(result));
    }

    /// <summary>Promote a user to Admin role. Admin only.</summary>
    [HttpPost("{id:guid}/promote")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> PromoteToAdmin(Guid id)
    {
        var result = await userService.PromoteToAdminAsync(id);
        return Ok(ApiResponse<UserResponse>.Ok(result, "User promoted to Admin."));
    }
}
