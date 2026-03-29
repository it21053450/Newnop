using FlowDesk.Api.Data;
using FlowDesk.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk.Api.Repositories;

public class ProjectRepository(AppDbContext db) : IProjectRepository
{
    public Task<Project?> GetByIdAsync(Guid id, bool includeRelated = false)
    {
        if (!includeRelated)
            return db.Projects.FindAsync(id).AsTask();

        return db.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .Include(p => p.Members).ThenInclude(m => m.User)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public Task<List<Project>> GetAllForUserAsync(Guid userId, bool isAdmin)
    {
        var query = db.Projects
            .Include(p => p.Owner)
            .Include(p => p.Tasks)
            .Include(p => p.Members).ThenInclude(m => m.User)
            .AsQueryable();

        if (!isAdmin)
            query = query.Where(p => p.Members.Any(m => m.UserId == userId));

        return query.OrderBy(p => p.CreatedAt).ToListAsync();
    }

    public Task<bool> ExistsAsync(Guid id) =>
        db.Projects.AnyAsync(p => p.Id == id);

    public async Task AddAsync(Project project)
    {
        await db.Projects.AddAsync(project);
    }

    public async Task AddMemberAsync(ProjectMember member)
    {
        await db.ProjectMembers.AddAsync(member);
    }

    public void Remove(Project project) => db.Projects.Remove(project);

    public void RemoveMember(ProjectMember member) => db.ProjectMembers.Remove(member);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
