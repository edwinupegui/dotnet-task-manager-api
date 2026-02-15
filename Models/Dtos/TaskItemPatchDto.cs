namespace TaskManagement.Api.Models.Dtos;

public sealed class TaskItemPatchDto
{
  public string? Title { get; set; }
  public bool? IsCompleted { get; set; }
  public int? UserId { get; set; }
}
