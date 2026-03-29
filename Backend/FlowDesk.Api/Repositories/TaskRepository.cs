using FlowDesk.Api.Data;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Enums;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk.Api.Repositories;

public class TaskRepository(AppDbContext db) : ITaskRepository
{
    public Task<TaskItem?> GetByIdAsync(Guid projectId, Guid taskId, bool includeRelated = false)
    {
        if (!includeRelated)
            return db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);

        return db.Tasks
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.ProjectId == projectId);
    }

    public async Task<(List<TaskItem> Items, int Total)> GetByProjectAsync(Guid projectId, TaskQueryParams q)
    {
        var query = db.Tasks
            .Include(t => t.Project)
            .Include(t => t.CreatedBy)
            .Include(t => t.Assignee)
            .Where(t => t.ProjectId == projectId)
            .AsQueryable();

        if (q.Status.HasValue)      query = query.Where(t => t.Status == q.Status.Value);
        if (q.Priority.HasValue)    query = query.Where(t => t.Priority == q.Priority.Value);
        if (q.AssigneeId.HasValue)  query = query.Where(t => t.AssigneeId == q.AssigneeId.Value);

        if (q.IsArchived.HasValue)
            query = query.Where(t => t.IsArchived == q.IsArchived.Value);
        else
            query = query.Where(t => !t.IsArchived);

        query = q.SortBy?.ToLower() switch
        {
            "status"    => q.SortDescending ? query.OrderByDescending(t => t.Status)    : query.OrderBy(t => t.Status),
            "priority"  => q.SortDescending ? query.OrderByDescending(t => t.Priority)  : query.OrderBy(t => t.Priority),
            "duedate"   => q.SortDescending ? query.OrderByDescending(t => t.DueDate)   : query.OrderBy(t => t.DueDate),
            _           => q.SortDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt),
        };

        var pageSize = Math.Clamp(q.PageSize, 1, 100);
        var page     = Math.Max(q.Page, 1);

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items, total);
    }

    public Task<bool> IsMemberAsync(Guid projectId, Guid userId) =>
        db.ProjectMembers.AnyAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);

    public async Task AddAsync(TaskItem task)
    {
        await db.Tasks.AddAsync(task);
    }

    public void Remove(TaskItem task) => db.Tasks.Remove(task);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
