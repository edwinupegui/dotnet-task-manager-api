using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var users = await _userService.GetAllAsync(ct);
        return Ok(users);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var user = await _userService.GetByIdAsync(id, ct);
        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserCreateDto userDto, CancellationToken ct)
    {
        var result = await _userService.CreateAsync(new User
        {
            Name = userDto.Name,
            Email = userDto.Email
        }, ct);

        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Replace(int id, [FromBody] UserUpdateDto userDto, CancellationToken ct)
    {
        if (userDto is null)
            return BadRequest();

        var result = await _userService.UpdateAsync(id, new User
        {
            Id = id,
            Name = userDto.Name,
            Email = userDto.Email
        }, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserPatchDto update, CancellationToken ct)
    {
        if (update is null)
            return BadRequest();

        if (update.Name is null && update.Email is null)
            return BadRequest("At least one field must be provided.");

        var existingUser = await _userService.GetByIdAsync(id, ct);
        if (existingUser is null)
            return NotFound();

        var userToUpdate = new User
        {
            Name = update.Name ?? existingUser.Name,
            Email = update.Email ?? existingUser.Email
        };

        var result = await _userService.UpdateAsync(id, userToUpdate, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _userService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return NoContent();
    }
}
