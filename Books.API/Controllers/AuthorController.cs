using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorController(IAuthorService _authorService, ILogger<AuthorController> _logger, IQueueService _queue) : ControllerBase
{
    //[Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(5000, cancellationToken);
            var authors = await _authorService.GetAllAuthorsAsync(cancellationToken);
            return Ok(authors);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return StatusCode(499, "Client Closed Request");
        }
        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuthorById([FromRoute] int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        return Ok(author);
    }

    [HttpPost]
    public async Task<IActionResult> AddAuthor([FromBody] AuthorCreateDTO authorDto, CancellationToken cancellationToken)
    {
        await _queue.PublishAsync("Authors", authorDto);
        int? id = await _authorService.CreateAuthorAsync(authorDto, cancellationToken);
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