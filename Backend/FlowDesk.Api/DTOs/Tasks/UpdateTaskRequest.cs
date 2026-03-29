using System.ComponentModel.DataAnnotations;
using FlowDesk.Api.Enums;

namespace FlowDesk.Api.DTOs.Tasks;

public class UpdateTaskRequest
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }
}
