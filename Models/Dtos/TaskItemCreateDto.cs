namespace TaskManagement.Api.Models.Dtos;

using System.ComponentModel.DataAnnotations;

public sealed class TaskItemCreateDto
{
  [Required]
  public string Title { get; set; } = default!;

  public bool? IsCompleted { get; set; }

  [Required]
  public int UserId { get; set; }
}
