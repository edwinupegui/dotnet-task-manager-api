namespace TaskManagement.Api.Models.Dtos;

using System.ComponentModel.DataAnnotations;

public sealed class UserCreateDto
{
  [Required]
  public string Name { get; set; } = default!;

  [Required]
  [EmailAddress]
  public string Email { get; set; } = default!;
}
