using FlowDesk.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace FlowDesk.Api.DTOs.Tasks;

public class UpdateTaskStatusRequest
{
    [Required]
    public TaskItemStatus Status { get; set; }
}
