using AutoMapper;
using FlowDesk.Api.DTOs.Projects;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Repositories;

namespace FlowDesk.Api.Services;

public class ProjectService(
    IProjectRepository projectRepo,
    IUserRepository userRepo,
    IMapper mapper,
    ILogger<ProjectService> logger) : IProjectService
{
    public async Task<ProjectResponse> CreateAsync(CreateProjectRequest request, Guid ownerId)
    {
        logger.LogInformation("Creating project '{Name}' for user {UserId}", request.Name, ownerId);

        var project = new Project
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            OwnerId = ownerId
        };

        await projectRepo.AddAsync(project);
        await projectRepo.AddMemberAsync(new ProjectMember { ProjectId = project.Id, UserId = ownerId });
        await projectRepo.SaveChangesAsync();

        logger.LogInformation("Project {ProjectId} created.", project.Id);
        var created = await projectRepo.GetByIdAsync(project.Id, includeRelated: true);
        return mapper.Map<ProjectResponse>(created);
    }

    public async Task<ProjectResponse> GetByIdAsync(Guid projectId, Guid requestingUserId)
    {
        var project = await projectRepo.GetByIdAsync(projectId, includeRelated: true)
            ?? throw new NotFoundException($"Project {projectId} not found.");
        return mapper.Map<ProjectResponse>(project);
    }

    public async Task<IEnumerable<ProjectResponse>> GetAllForUserAsync(Guid userId, bool isAdmin)
    {
        var projects = await projectRepo.GetAllForUserAsync(userId, isAdmin);
        return mapper.Map<IEnumerable<ProjectResponse>>(projects);
    }

    public async Task<ProjectResponse> UpdateAsync(Guid projectId, UpdateProjectRequest request, Guid requestingUserId, bool isAdmin)
    {
        var project = await projectRepo.GetByIdAsync(projectId, includeRelated: true)
            ?? throw new NotFoundException($"Project {projectId} not found.");

        if (!isAdmin && project.OwnerId != requestingUserId)
            throw new ForbiddenException("Only the project owner or an admin can update this project.");

        logger.LogInformation("Updating project {ProjectId} by user {UserId}", projectId, requestingUserId);

        project.Name = request.Name.Trim();
        project.Description = request.Description?.Trim();
        await projectRepo.SaveChangesAsync();
        return mapper.Map<ProjectResponse>(project);
    }

    public async Task DeleteAsync(Guid projectId, Guid requestingUserId, bool isAdmin)
    {
        var project = await projectRepo.GetByIdAsync(projectId)
            ?? throw new NotFoundException($"Project {projectId} not found.");

        if (!isAdmin && project.OwnerId != requestingUserId)
            throw new ForbiddenException("Only the project owner or an admin can delete this project.");

        logger.LogInformation("Deleting project {ProjectId} by user {UserId}", projectId, requestingUserId);
        projectRepo.Remove(project);
        await projectRepo.SaveChangesAsync();
    }

    public async Task AddMemberAsync(Guid projectId, Guid userId, Guid requestingUserId, bool isAdmin)
    {
        var project = await projectRepo.GetByIdAsync(projectId, includeRelated: true)
            ?? throw new NotFoundException($"Project {projectId} not found.");

        if (!isAdmin && project.OwnerId != requestingUserId)
            throw new ForbiddenException("Only the project owner or an admin can manage members.");

        if (!await userRepo.ExistsAsync(userId))
            throw new NotFoundException($"User {userId} not found.");

        if (project.Members.Any(m => m.UserId == userId))
            throw new ConflictException("User is already a member of this project.");

        logger.LogInformation("Adding user {UserId} to project {ProjectId}", userId, projectId);
        await projectRepo.AddMemberAsync(new ProjectMember { ProjectId = projectId, UserId = userId });
        await projectRepo.SaveChangesAsync();
    }

    public async Task RemoveMemberAsync(Guid projectId, Guid userId, Guid requestingUserId, bool isAdmin)
    {
        var project = await projectRepo.GetByIdAsync(projectId, includeRelated: true)
            ?? throw new NotFoundException($"Project {projectId} not found.");

        if (!isAdmin && project.OwnerId != requestingUserId)
            throw new ForbiddenException("Only the project owner or an admin can manage members.");

        if (project.OwnerId == userId)
            throw new ValidationException("Cannot remove the project owner from their own project.");

        var member = project.Members.FirstOrDefault(m => m.UserId == userId)
            ?? throw new NotFoundException("User is not a member of this project.");

        logger.LogInformation("Removing user {UserId} from project {ProjectId}", userId, projectId);
        projectRepo.RemoveMember(member);
        await projectRepo.SaveChangesAsync();
    }
}
