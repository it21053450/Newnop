using System.Security.Claims;
using FlowDesk.Api.DTOs.Common;
using FlowDesk.Api.DTOs.Projects;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowDesk.Api.Controllers;

/// <summary>Manage projects and their members.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController(IProjectService projectService) : ControllerBase
{
    /// <summary>Create a new project. The calling user becomes the owner.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), 201)]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        var result = await projectService.CreateAsync(request, GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, ApiResponse<ProjectResponse>.Ok(result));
    }

    /// <summary>List all projects visible to the calling user. Admins see all projects.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ProjectResponse>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var result = await projectService.GetAllForUserAsync(GetUserId(), IsAdmin());
        return Ok(ApiResponse<IEnumerable<ProjectResponse>>.Ok(result));
    }

    /// <summary>Get a project by its ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await projectService.GetByIdAsync(id, GetUserId());
        return Ok(ApiResponse<ProjectResponse>.Ok(result));
    }

    /// <summary>Update an existing project. Owner or Admin only.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ProjectResponse>), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProjectRequest request)
    {
        var result = await projectService.UpdateAsync(id, request, GetUserId(), IsAdmin());
        return Ok(ApiResponse<ProjectResponse>.Ok(result));
    }

    /// <summary>Delete a project. Owner or Admin only.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await projectService.DeleteAsync(id, GetUserId(), IsAdmin());
        return NoContent();
    }

    /// <summary>Add a user to a project as a member. Owner or Admin only.</summary>
    [HttpPost("{id:guid}/members/{userId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    [ProducesResponseType(409)]
    public async Task<IActionResult> AddMember(Guid id, Guid userId)
    {
        await projectService.AddMemberAsync(id, userId, GetUserId(), IsAdmin());
        return NoContent();
    }

    /// <summary>Remove a member from a project. Owner or Admin only.</summary>
    [HttpDelete("{id:guid}/members/{userId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RemoveMember(Guid id, Guid userId)
    {
        await projectService.RemoveMemberAsync(id, userId, GetUserId(), IsAdmin());
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User identity not found."));

    private bool IsAdmin() =>
        User.IsInRole("Admin");
}
