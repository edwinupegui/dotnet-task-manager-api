namespace TaskManagement.Api.Models.Dtos;

using System.ComponentModel.DataAnnotations;

public sealed class UserPatchDto
{
  public string? Name { get; set; }

  [EmailAddress]
  public string? Email { get; set; }
}
