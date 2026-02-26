using AutoMapper;
using Books.Application.DTOs.BookDTOs;
using Books.Application.Interfaces.Repositories;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly IMapper _mapper;

    public BookService(IBookRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // Створення книги
    public async Task<int?> CreateBookAsync(BookCreateDTO dto)
    {
        var book = _mapper.Map<BookEntity>(dto);
        return await _repository.AddBookAsync(book, dto.AuthorsId);
    }

    // Отримати книгу по Id
    public async Task<BookReadDTO?> GetBookByIdAsync(int id)
    {
        var book = await _repository.GetBookByIdAsync(id);
        if (book == null) return null;

        var dto = _mapper.Map<BookReadDTO>(book);
        return dto;
    }

    // Отримати всі книги
    public async Task<ICollection<BookReadDTO>> GetAllBooksAsync()
    {
        var books = await _repository.GetAllBooksAsync();
        return _mapper.Map<ICollection<BookReadDTO>>(books);
    }

    // Отримати книг за їхніми ID
    public async Task<ICollection<BookReadDTO>> FilterBooksPagin(int page, int limit)
    {
        if (page <= 0 || limit <= 0 || limit > 10)
        {
            return null;
        }
        else
        {
            ICollection<int> ids = Enumerable.Range(page - 1, (page - 1) * 10 + limit + 1).ToList();
            var books = await _repository.GetBooksByIds(ids);
            return _mapper.Map<ICollection<BookReadDTO>>(books);
        }
    }
}
