using Books.Application.DTOs.BookDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces.Services;

public interface IBookService
{
    /// <summary>
    /// Створює нову книгу разом з авторами і жанром
    /// </summary>
    /// <param name="dto">DTO для створення книги</param>
    /// <returns>Id створеної книги</returns>
    Task<int?> CreateBookAsync(BookCreateDTO dto);

    /// <summary>
    /// Повертає книгу по Id
    /// </summary>
    /// <param name="id">Id книги</param>
    /// <returns>BookReadDto або null, якщо не знайдено</returns>
    Task<BookReadDTO?> GetBookByIdAsync(int id);

    /// <summary>
    /// Повертає всі книги
    /// </summary>
    /// <returns>Колекція BookReadDto</returns>
    Task<ICollection<BookReadDTO>> GetAllBooksAsync();

    /// <summary>
    /// Returns books by their IDs
    /// </summary>
    /// <returns>Collection of BookReadDTO</returns>
    Task<ICollection<BookReadDTO>> FilterBooksPagin(int page, int limit);

}
