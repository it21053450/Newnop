using AutoMapper;
using FlowDesk.Api.DTOs.Projects;
using FlowDesk.Api.DTOs.Tasks;
using FlowDesk.Api.Entities;
using FlowDesk.Api.Enums;
using FlowDesk.Api.Exceptions;
using FlowDesk.Api.Mappings;
using FlowDesk.Api.Repositories;
using FlowDesk.Api.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FlowDesk.Tests.Services;

public class TaskServiceTests
{
    private static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>()).CreateMapper();

    private static async Task<(TaskService taskSvc, ProjectService projSvc, Api.Data.AppDbContext db, User user, Guid projectId)>
        SetupAsync(string dbName)
    {
        var db          = TestDbContextFactory.Create(dbName);
        var projectRepo = new ProjectRepository(db);
        var userRepo    = new UserRepository(db);
        var taskRepo    = new TaskRepository(db);
        var mapper      = CreateMapper();
        var user        = new User { Id = Guid.NewGuid(), Name = "Dev", Email = "dev@test.com", PasswordHash = "x", Role = UserRole.Member };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var projSvc = new ProjectService(projectRepo, userRepo, mapper, NullLogger<ProjectService>.Instance);
        var project = await projSvc.CreateAsync(new CreateProjectRequest { Name = "TestProject" }, user.Id);
        var taskSvc = new TaskService(taskRepo, projectRepo, mapper, NullLogger<TaskService>.Instance);
        return (taskSvc, projSvc, db, user, project.Id);
    }

    [Fact]
    public async Task CreateTask_ValidRequest_ReturnsTask()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(CreateTask_ValidRequest_ReturnsTask));
        var result = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Fix bug", Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(3) }, user.Id);
        result.Should().NotBeNull();
        result.Title.Should().Be("Fix bug");
        result.Priority.Should().Be(TaskPriority.High);
        result.Status.Should().Be(TaskItemStatus.ToDo);
        result.IsArchived.Should().BeFalse();
    }

    [Fact]
    public async Task CreateTask_WithPastDueDate_ThrowsValidationException()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(CreateTask_WithPastDueDate_ThrowsValidationException));
        var act = () => svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Old task", DueDate = DateTime.UtcNow.AddDays(-1) }, user.Id);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task UpdateStatus_ValidTransition_Succeeds()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(UpdateStatus_ValidTransition_Succeeds));
        var task    = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Task A" }, user.Id);
        var updated = await svc.UpdateStatusAsync(projectId, task.Id, TaskItemStatus.InProgress, user.Id, isAdmin: false);
        updated.Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task UpdateStatus_InvalidTransition_ThrowsValidationException()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(UpdateStatus_InvalidTransition_ThrowsValidationException));
        var task = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Task B" }, user.Id);
        var act  = () => svc.UpdateStatusAsync(projectId, task.Id, TaskItemStatus.Done, user.Id, isAdmin: false);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task ArchiveTask_DoneTask_Succeeds()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(ArchiveTask_DoneTask_Succeeds));
        var task = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Task C" }, user.Id);
        await svc.UpdateStatusAsync(projectId, task.Id, TaskItemStatus.InProgress, user.Id, isAdmin: false);
        await svc.UpdateStatusAsync(projectId, task.Id, TaskItemStatus.Done,       user.Id, isAdmin: false);
        var archived = await svc.ArchiveAsync(projectId, task.Id, user.Id, isAdmin: false);
        archived.IsArchived.Should().BeTrue();
        archived.ArchivedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ArchiveTask_ActiveTask_ThrowsValidationException()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(ArchiveTask_ActiveTask_ThrowsValidationException));
        var task = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Task D" }, user.Id);
        var act  = () => svc.ArchiveAsync(projectId, task.Id, user.Id, isAdmin: false);
        await act.Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task GetByProject_WithStatusFilter_ReturnsFilteredResults()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(GetByProject_WithStatusFilter_ReturnsFilteredResults));
        await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Todo Task" }, user.Id);
        var ip = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "InProgress Task" }, user.Id);
        await svc.UpdateStatusAsync(projectId, ip.Id, TaskItemStatus.InProgress, user.Id, isAdmin: false);
        var result = await svc.GetByProjectAsync(projectId, new TaskQueryParams { Status = TaskItemStatus.InProgress }, user.Id, isAdmin: false);
        result.Items.Should().HaveCount(1);
        result.Items.First().Status.Should().Be(TaskItemStatus.InProgress);
    }

    [Fact]
    public async Task DeleteTask_ByNonCreator_ThrowsForbiddenException()
    {
        var (svc, _, db, creator, projectId) = await SetupAsync(nameof(DeleteTask_ByNonCreator_ThrowsForbiddenException));
        var otherUser = new User { Id = Guid.NewGuid(), Name = "Other", Email = "other2@test.com", PasswordHash = "x", Role = UserRole.Member };
        db.Users.Add(otherUser);
        db.ProjectMembers.Add(new ProjectMember { ProjectId = projectId, UserId = otherUser.Id });
        await db.SaveChangesAsync();
        var task = await svc.CreateAsync(projectId, new CreateTaskRequest { Title = "Task E" }, creator.Id);
        var act  = () => svc.DeleteAsync(projectId, task.Id, otherUser.Id, isAdmin: false);
        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task GetByProject_Pagination_ReturnsCorrectPage()
    {
        var (svc, _, _, user, projectId) = await SetupAsync(nameof(GetByProject_Pagination_ReturnsCorrectPage));
        for (int i = 1; i <= 5; i++)
            await svc.CreateAsync(projectId, new CreateTaskRequest { Title = $"Task {i}" }, user.Id);
        var page1 = await svc.GetByProjectAsync(projectId, new TaskQueryParams { Page = 1, PageSize = 2 }, user.Id, isAdmin: false);
        var page2 = await svc.GetByProjectAsync(projectId, new TaskQueryParams { Page = 2, PageSize = 2 }, user.Id, isAdmin: false);
        page1.TotalCount.Should().Be(5);
        page1.Items.Should().HaveCount(2);
        page2.Items.Should().HaveCount(2);
        page1.HasNextPage.Should().BeTrue();
    }
}
