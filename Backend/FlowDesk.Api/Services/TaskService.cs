using AutoMapper;
using FlowDesk.Api.DTOs.Common;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Repositories;

namespace FlowDesk.Api.Services;

public class TaskService(
    ITaskRepository taskRepo,
    IProjectRepository projectRepo,
    IMapper mapper,
    ILogger<TaskService> logger) : ITaskService
{
    public async Task<TaskResponse> CreateAsync(Guid projectId, CreateTaskRequest request, Guid createdById)
    {
        if (!await projectRepo.ExistsAsync(projectId))
            throw new NotFoundException($"Project {projectId} not found.");

        if (!await taskRepo.IsMemberAsync(projectId, createdById))
            throw new ForbiddenException("You are not a member of this project.");

        if (request.DueDate.HasValue && request.DueDate.Value.ToUniversalTime() < DateTime.UtcNow.Date)
            throw new ValidationException("Due date cannot be in the past.");

        if (request.AssigneeId.HasValue && !await taskRepo.IsMemberAsync(projectId, request.AssigneeId.Value))
            throw new ValidationException("Assignee must be a member of the project.");

        var task = new TaskItem
        {
            Title       = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority    = request.Priority,
            AssigneeId  = request.AssigneeId,
            DueDate     = request.DueDate.HasValue ? DateTime.SpecifyKind(request.DueDate.Value, DateTimeKind.Utc) : null,
            ProjectId   = projectId,
            CreatedById = createdById
        };

        await taskRepo.AddAsync(task);
        await taskRepo.SaveChangesAsync();

        logger.LogInformation("Task {TaskId} '{Title}' created in project {ProjectId}", task.Id, task.Title, projectId);

        var created = await taskRepo.GetByIdAsync(projectId, task.Id, includeRelated: true);
        return mapper.Map<TaskResponse>(created);
    }

    public async Task<TaskResponse> GetByIdAsync(Guid projectId, Guid taskId)
    {
        var task = await taskRepo.GetByIdAsync(projectId, taskId, includeRelated: true)
            ?? throw new NotFoundException($"Task {taskId} not found in project {projectId}.");
        return mapper.Map<TaskResponse>(task);
    }

    public async Task<PagedResult<TaskResponse>> GetByProjectAsync(Guid projectId, TaskQueryParams q, Guid requestingUserId, bool isAdmin)
    {
        if (!await projectRepo.ExistsAsync(projectId))
            throw new NotFoundException($"Project {projectId} not found.");

        if (!isAdmin && !await taskRepo.IsMemberAsync(projectId, requestingUserId))
            throw new ForbiddenException("You are not a member of this project.");

        var (items, total) = await taskRepo.GetByProjectAsync(projectId, q);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var page     = Math.Max(q.Page, 1);

        return new PagedResult<TaskResponse>
        {
            Items      = mapper.Map<IEnumerable<TaskResponse>>(items),
            TotalCount = total,
            Page       = page,
            PageSize   = pageSize
        };
    }

    public async Task<TaskResponse> UpdateAsync(Guid projectId, Guid taskId, UpdateTaskRequest request, Guid requestingUserId, bool isAdmin)
    {
        var task = await GetTaskOrThrowAsync(projectId, taskId);
        EnsureCanModify(task, requestingUserId, isAdmin);

        if (task.IsArchived)
            throw new ValidationException("Cannot update an archived task. Unarchive it first.");

        if (request.DueDate.HasValue && request.DueDate.Value.ToUniversalTime() < DateTime.UtcNow.Date)
            throw new ValidationException("Due date cannot be in the past.");

        if (request.AssigneeId.HasValue && !await taskRepo.IsMemberAsync(projectId, request.AssigneeId.Value))
            throw new ValidationException("Assignee must be a member of the project.");

        task.Title       = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Priority    = request.Priority;
        task.AssigneeId  = request.AssigneeId;
        task.DueDate     = request.DueDate.HasValue ? DateTime.SpecifyKind(request.DueDate.Value, DateTimeKind.Utc) : null;
        task.UpdatedAt   = DateTime.UtcNow;

        await taskRepo.SaveChangesAsync();
        logger.LogInformation("Task {TaskId} updated by user {UserId}", taskId, requestingUserId);
        return mapper.Map<TaskResponse>(task);
    }

    public async Task<TaskResponse> UpdateStatusAsync(Guid projectId, Guid taskId, TaskItemStatus newStatus, Guid requestingUserId, bool isAdmin)
    {
        var task = await GetTaskOrThrowAsync(projectId, taskId);
        EnsureCanModify(task, requestingUserId, isAdmin);

        if (task.IsArchived)
            throw new ValidationException("Cannot change status of an archived task. Unarchive it first.");

        ValidateStatusTransition(task.Status, newStatus);

        task.Status    = newStatus;
        task.UpdatedAt = DateTime.UtcNow;
        await taskRepo.SaveChangesAsync();

        logger.LogInformation("Task {TaskId} status changed to {Status} by user {UserId}", taskId, newStatus, requestingUserId);
        return mapper.Map<TaskResponse>(task);
    }

    public async Task<TaskResponse> ArchiveAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin)
    {
        var task = await GetTaskOrThrowAsync(projectId, taskId);
        EnsureCanModify(task, requestingUserId, isAdmin);

        if (task.IsArchived)
            throw new ConflictException("Task is already archived.");

        if (task.Status is not (TaskItemStatus.Done or TaskItemStatus.Cancelled))
            throw new ValidationException("Only Done or Cancelled tasks can be archived.");

        task.IsArchived = true;
        task.ArchivedAt = DateTime.UtcNow;
        task.UpdatedAt  = DateTime.UtcNow;
        await taskRepo.SaveChangesAsync();

        logger.LogInformation("Task {TaskId} archived by user {UserId}", taskId, requestingUserId);
        return mapper.Map<TaskResponse>(task);
    }

    public async Task<TaskResponse> UnarchiveAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin)
    {
        var task = await GetTaskOrThrowAsync(projectId, taskId);
        EnsureCanModify(task, requestingUserId, isAdmin);

        if (!task.IsArchived)
            throw new ConflictException("Task is not archived.");

        task.IsArchived = false;
        task.ArchivedAt = null;
        task.UpdatedAt  = DateTime.UtcNow;
        await taskRepo.SaveChangesAsync();

        logger.LogInformation("Task {TaskId} unarchived by user {UserId}", taskId, requestingUserId);
        return mapper.Map<TaskResponse>(task);
    }

    public async Task DeleteAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin)
    {
        var task = await GetTaskOrThrowAsync(projectId, taskId);

        if (!isAdmin && task.CreatedById != requestingUserId)
            throw new ForbiddenException("Only the task creator or an admin can delete this task.");

        taskRepo.Remove(task);
        await taskRepo.SaveChangesAsync();
        logger.LogInformation("Task {TaskId} deleted by user {UserId}", taskId, requestingUserId);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    private async Task<TaskItem> GetTaskOrThrowAsync(Guid projectId, Guid taskId) =>
        await taskRepo.GetByIdAsync(projectId, taskId, includeRelated: true)
            ?? throw new NotFoundException($"Task {taskId} not found in project {projectId}.");

    private static void EnsureCanModify(TaskItem task, Guid requestingUserId, bool isAdmin)
    {
        if (!isAdmin && task.CreatedById != requestingUserId && task.AssigneeId != requestingUserId)
            throw new ForbiddenException("You do not have permission to modify this task.");
    }

    private static void ValidateStatusTransition(TaskItemStatus current, TaskItemStatus next)
    {
        var allowed = current switch
        {
            TaskItemStatus.ToDo       => new[] { TaskItemStatus.InProgress, TaskItemStatus.Cancelled },
            TaskItemStatus.InProgress => new[] { TaskItemStatus.Done, TaskItemStatus.ToDo, TaskItemStatus.Cancelled },
            TaskItemStatus.Done       => new[] { TaskItemStatus.Cancelled },
            TaskItemStatus.Cancelled  => Array.Empty<TaskItemStatus>(),
            _                         => Array.Empty<TaskItemStatus>()
        };

        if (!allowed.Contains(next))
            throw new ValidationException($"Cannot transition task from '{current}' to '{next}'. Allowed: {string.Join(", ", allowed)}.");
    }
}
