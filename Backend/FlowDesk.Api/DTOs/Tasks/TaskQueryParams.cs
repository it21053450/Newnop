using FlowDesk.Api.Enums;

namespace FlowDesk.Api.DTOs.Tasks;

public class TaskQueryParams
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public Guid? AssigneeId { get; set; }
    public bool? IsArchived { get; set; }
    public string? SortBy { get; set; }       // "status" | "priority" | "dueDate" | "createdAt"
    public bool SortDescending { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
