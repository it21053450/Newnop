using FlowDesk.Api.Entities;

namespace FlowDesk.Api.Repositories;

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid id, bool includeRelated = false);
    Task<List<Project>> GetAllForUserAsync(Guid userId, bool isAdmin);
    Task<bool> ExistsAsync(Guid id);
    Task AddAsync(Project project);
    Task AddMemberAsync(ProjectMember member);
    void Remove(Project project);
    void RemoveMember(ProjectMember member);
    Task SaveChangesAsync();
}
