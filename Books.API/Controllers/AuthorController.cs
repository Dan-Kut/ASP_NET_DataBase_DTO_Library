using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorController(IAuthorService _authorService) : ControllerBase
{
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuthorById([FromRoute] int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> AddAuthor([FromBody] AuthorCreateDTO authorDto)
    {
        int? id = await _authorService.CreateAuthorAsync(authorDto);
        if (id != null)
        {
            return CreatedAtAction(nameof(GetAuthorById), new { id }, id);
        }
        else
        {
            return BadRequest();
        }
    }
}