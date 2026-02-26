using Books.Application.DTOs.UserDTOs;
using Books.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController(IUserService _userService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginDTO loginDto)
    {
        var token = await _userService.LoginAsync(loginDto);
        if(token != null)
            return Ok(new { Token = token });
        else
            return Unauthorized();
    }
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }
    [HttpGet("{email}")]
    public async Task<IActionResult> GetUserByEmail([FromRoute] string email)
    {
        var user = await _userService.GetUserByEmailAsync(email);
        if(user == null)
            return NotFound();
        else
            return Ok(user);
    }
    [HttpPost]
    public async Task<IActionResult> AddUser([FromBody] UserCreateDTO userDto)
    {
        var email = await _userService.CreateUserAsync(userDto);
        if(email != null)
        {
            return CreatedAtAction(nameof(GetUserByEmail), new { email }, email);
        }
        else
        {
            return BadRequest();
        }
    }
}
