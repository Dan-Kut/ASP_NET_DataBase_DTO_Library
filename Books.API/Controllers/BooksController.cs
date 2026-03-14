using Books.Application.DTOs.BookDTOs;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Books.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService _bookService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await _bookService.GetAllBooksAsync();
        return Ok(books);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookById([FromRoute]int id)
    {
        throw new Exception("fail");
        var book = await _bookService.GetBookByIdAsync(id);
        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] BookCreateDTO bookDto)
    {
        int? id = await _bookService.CreateBookAsync(bookDto);
        if(id != null)
        {
            return CreatedAtAction(nameof(GetBookById), new {id}, id);
        }
        else
        {
            return BadRequest();
        }
    }
    [HttpGet("/filter")]
    public async Task<IActionResult> GetBooksByIds([FromQuery] int page, [FromQuery] int limit)
    {
        var books = await _bookService.FilterBooksPagin(page, limit);
        if(books == null)
            return BadRequest();
        else
            return Ok(books);
    }


}
