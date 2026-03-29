using AutoMapper;
using FlowDesk.Api.DTOs.Projects;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Mappings;
using FlowDesk.Api.Repositories;
using FlowDesk.Api.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FlowDesk.Tests.Services;

public class ProjectServiceTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();

    private static (ProjectService svc, Api.Data.AppDbContext db, User owner) CreateSetup(string dbName)
    {
        var db         = TestDbContextFactory.Create(dbName);
        var projectRepo = new ProjectRepository(db);
        var userRepo    = new UserRepository(db);
        var owner       = new User { Id = Guid.NewGuid(), Name = "Owner", Email = "owner@test.com", PasswordHash = "x", Role = UserRole.Member };
        db.Users.Add(owner);
        db.SaveChanges();
        return (new ProjectService(projectRepo, userRepo, CreateMapper(), NullLogger<ProjectService>.Instance), db, owner);
    }

    [Fact]
    public async Task CreateProject_AddsProjectAndOwnerAsMember()
    {
        var (svc, _, owner) = CreateSetup(nameof(CreateProject_AddsProjectAndOwnerAsMember));
        var result = await svc.CreateAsync(new CreateProjectRequest { Name = "Alpha", Description = "Test" }, owner.Id);
        result.Should().NotBeNull();
        result.Name.Should().Be("Alpha");
        result.OwnerId.Should().Be(owner.Id);
        result.Members.Should().HaveCount(1);
        result.Members[0].UserId.Should().Be(owner.Id);
    }

    [Fact]
    public async Task GetById_NonExistentProject_ThrowsNotFoundException()
    {
        var (svc, _, owner) = CreateSetup(nameof(GetById_NonExistentProject_ThrowsNotFoundException));
        var act = () => svc.GetByIdAsync(Guid.NewGuid(), owner.Id);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateProject_ByNonOwner_ThrowsForbiddenException()
    {
        var (svc, db, owner) = CreateSetup(nameof(UpdateProject_ByNonOwner_ThrowsForbiddenException));
        var project    = await svc.CreateAsync(new CreateProjectRequest { Name = "Beta" }, owner.Id);
        var otherUser  = new User { Id = Guid.NewGuid(), Name = "Other", Email = "other@test.com", PasswordHash = "x", Role = UserRole.Member };
        db.Users.Add(otherUser);
        await db.SaveChangesAsync();
        var act = () => svc.UpdateAsync(project.Id, new UpdateProjectRequest { Name = "Hacked" }, otherUser.Id, isAdmin: false);
        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task AddMember_NonExistentUser_ThrowsNotFoundException()
    {
        var (svc, _, owner) = CreateSetup(nameof(AddMember_NonExistentUser_ThrowsNotFoundException));
        var project = await svc.CreateAsync(new CreateProjectRequest { Name = "Gamma" }, owner.Id);
        var act = () => svc.AddMemberAsync(project.Id, Guid.NewGuid(), owner.Id, isAdmin: false);
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task AddMember_AlreadyMember_ThrowsConflictException()
    {
        var (svc, _, owner) = CreateSetup(nameof(AddMember_AlreadyMember_ThrowsConflictException));
        var project = await svc.CreateAsync(new CreateProjectRequest { Name = "Delta" }, owner.Id);
        var act = () => svc.AddMemberAsync(project.Id, owner.Id, owner.Id, isAdmin: false);
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task DeleteProject_ByOwner_Succeeds()
    {
        var (svc, db, owner) = CreateSetup(nameof(DeleteProject_ByOwner_Succeeds));
        var project = await svc.CreateAsync(new CreateProjectRequest { Name = "Epsilon" }, owner.Id);
        await svc.DeleteAsync(project.Id, owner.Id, isAdmin: false);
        db.Projects.Any(p => p.Id == project.Id).Should().BeFalse();
    }

    [Fact]
    public async Task GetAllForUser_OnlyReturnsUserProjects()
    {
        var db          = TestDbContextFactory.Create(nameof(GetAllForUser_OnlyReturnsUserProjects));
        var projectRepo = new ProjectRepository(db);
        var userRepo    = new UserRepository(db);
        var user1       = new User { Id = Guid.NewGuid(), Name = "U1", Email = "u1@t.com", PasswordHash = "x", Role = UserRole.Member };
        var user2       = new User { Id = Guid.NewGuid(), Name = "U2", Email = "u2@t.com", PasswordHash = "x", Role = UserRole.Member };
        db.Users.AddRange(user1, user2);
        await db.SaveChangesAsync();
        var svc = new ProjectService(projectRepo, userRepo, CreateMapper(), NullLogger<ProjectService>.Instance);
        await svc.CreateAsync(new CreateProjectRequest { Name = "P1" }, user1.Id);
        await svc.CreateAsync(new CreateProjectRequest { Name = "P2" }, user2.Id);
        var user1Projects = await svc.GetAllForUserAsync(user1.Id, isAdmin: false);
        user1Projects.Should().HaveCount(1);
        user1Projects.First().Name.Should().Be("P1");
    }
}
