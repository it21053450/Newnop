using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Entities;

namespace FlowDesk.Api.Repositories;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid projectId, Guid taskId, bool includeRelated = false);
    Task<(List<TaskItem> Items, int Total)> GetByProjectAsync(Guid projectId, TaskQueryParams q);
    Task<bool> IsMemberAsync(Guid projectId, Guid userId);
    Task AddAsync(TaskItem task);
    void Remove(TaskItem task);
    Task SaveChangesAsync();
}
