using FlowDesk.Api.DTOs.Common;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Enums;

namespace FlowDesk.Api.Services;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(Guid projectId, CreateTaskRequest request, Guid createdById);
    Task<TaskResponse> GetByIdAsync(Guid projectId, Guid taskId);
    Task<PagedResult<TaskResponse>> GetByProjectAsync(Guid projectId, TaskQueryParams queryParams, Guid requestingUserId, bool isAdmin);
    Task<TaskResponse> UpdateAsync(Guid projectId, Guid taskId, UpdateTaskRequest request, Guid requestingUserId, bool isAdmin);
    Task<TaskResponse> UpdateStatusAsync(Guid projectId, Guid taskId, TaskItemStatus newStatus, Guid requestingUserId, bool isAdmin);
    Task<TaskResponse> ArchiveAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin);
    Task<TaskResponse> UnarchiveAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin);
    Task DeleteAsync(Guid projectId, Guid taskId, Guid requestingUserId, bool isAdmin);
}
