using System.ComponentModel.DataAnnotations;

namespace FlowDesk.Api.DTOs.Projects;

public class CreateProjectRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }
}
