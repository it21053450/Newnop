using FlowDesk.Api.DTOs.Projects;

namespace FlowDesk.Api.Services;

public interface IProjectService
{
    Task<ProjectResponse> CreateAsync(CreateProjectRequest request, Guid ownerId);
    Task<ProjectResponse> GetByIdAsync(Guid projectId, Guid requestingUserId);
    Task<IEnumerable<ProjectResponse>> GetAllForUserAsync(Guid userId, bool isAdmin);
    Task<ProjectResponse> UpdateAsync(Guid projectId, UpdateProjectRequest request, Guid requestingUserId, bool isAdmin);
    Task DeleteAsync(Guid projectId, Guid requestingUserId, bool isAdmin);
    Task AddMemberAsync(Guid projectId, Guid userId, Guid requestingUserId, bool isAdmin);
    Task RemoveMemberAsync(Guid projectId, Guid userId, Guid requestingUserId, bool isAdmin);
}
