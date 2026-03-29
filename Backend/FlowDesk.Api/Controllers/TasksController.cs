using System.Security.Claims;
using FlowDesk.Api.DTOs.Common;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowDesk.Api.Controllers;

/// <summary>Manage tasks within a project.</summary>
[ApiController]
[Route("api/projects/{projectId:guid}/tasks")]
[Authorize]
public class TasksController(ITaskService taskService) : ControllerBase
{
    /// <summary>Create a new task in a project.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Create(Guid projectId, [FromBody] CreateTaskRequest request)
    {
        var result = await taskService.CreateAsync(projectId, request, GetUserId());
        return CreatedAtAction(nameof(GetById), new { projectId, id = result.Id }, ApiResponse<TaskResponse>.Ok(result));
    }

    /// <summary>
    /// List tasks in a project. Supports filtering by status, priority, assignee,
    /// and archived state. Also supports sorting and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TaskResponse>>), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetAll(Guid projectId, [FromQuery] TaskQueryParams query)
    {
        var result = await taskService.GetByProjectAsync(projectId, query, GetUserId(), IsAdmin());
        return Ok(ApiResponse<PagedResult<TaskResponse>>.Ok(result));
    }

    /// <summary>Get a specific task by its ID.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid projectId, Guid id)
    {
        var result = await taskService.GetByIdAsync(projectId, id);
        return Ok(ApiResponse<TaskResponse>.Ok(result));
    }

    /// <summary>Update a task's title, description, priority, assignee, or due date.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update(Guid projectId, Guid id, [FromBody] UpdateTaskRequest request)
    {
        var result = await taskService.UpdateAsync(projectId, id, request, GetUserId(), IsAdmin());
        return Ok(ApiResponse<TaskResponse>.Ok(result));
    }

    /// <summary>Move a task to a new workflow status (e.g., ToDo → InProgress → Done).</summary>
    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateStatus(Guid projectId, Guid id, [FromBody] UpdateTaskStatusRequest request)
    {
        var result = await taskService.UpdateStatusAsync(projectId, id, request.Status, GetUserId(), IsAdmin());
        return Ok(ApiResponse<TaskResponse>.Ok(result));
    }

    /// <summary>Archive a task (must be Done or Cancelled). Preserves history.</summary>
    [HttpPost("{id:guid}/archive")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Archive(Guid projectId, Guid id)
    {
        var result = await taskService.ArchiveAsync(projectId, id, GetUserId(), IsAdmin());
        return Ok(ApiResponse<TaskResponse>.Ok(result, "Task archived successfully."));
    }

    /// <summary>Restore an archived task back to active.</summary>
    [HttpPost("{id:guid}/unarchive")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Unarchive(Guid projectId, Guid id)
    {
        var result = await taskService.UnarchiveAsync(projectId, id, GetUserId(), IsAdmin());
        return Ok(ApiResponse<TaskResponse>.Ok(result, "Task unarchived successfully."));
    }

    /// <summary>Permanently delete a task. Creator or Admin only.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid projectId, Guid id)
    {
        await taskService.DeleteAsync(projectId, id, GetUserId(), IsAdmin());
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedException("User identity not found."));

    private bool IsAdmin() => User.IsInRole("Admin");
}
