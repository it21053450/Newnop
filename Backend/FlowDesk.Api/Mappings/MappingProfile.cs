using AutoMapper;
using FlowDesk.Api.DTOs.Projects;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.DTOs.Users;
using FlowDesk.Api.Entities;

namespace FlowDesk.Api.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── User ─────────────────────────────────────────────────────────────
        CreateMap<User, UserResponse>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        // ── Project ───────────────────────────────────────────────────────────
        CreateMap<Project, ProjectResponse>()
            .ForMember(d => d.OwnerName,  o => o.MapFrom(s => s.Owner.Name))
            .ForMember(d => d.TaskCount,  o => o.MapFrom(s => s.Tasks.Count))
            .ForMember(d => d.Members,    o => o.MapFrom(s => s.Members));

        CreateMap<ProjectMember, ProjectMemberResponse>()
            .ForMember(d => d.Name,     o => o.MapFrom(s => s.User.Name))
            .ForMember(d => d.Email,    o => o.MapFrom(s => s.User.Email));

        // ── Task ──────────────────────────────────────────────────────────────
        CreateMap<TaskItem, TaskResponse>()
            .ForMember(d => d.StatusName,    o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PriorityName,  o => o.MapFrom(s => s.Priority.ToString()))
            .ForMember(d => d.ProjectName,   o => o.MapFrom(s => s.Project != null ? s.Project.Name : string.Empty))
            .ForMember(d => d.CreatedByName, o => o.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Name : string.Empty))
            .ForMember(d => d.AssigneeName,  o => o.MapFrom(s => s.Assignee != null ? s.Assignee.Name : null));
    }
}
