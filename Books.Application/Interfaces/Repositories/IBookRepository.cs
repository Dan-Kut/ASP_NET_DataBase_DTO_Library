using Books.Domain.Entities;
using Books.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Books.Application.DTOs.BookDTOs;

namespace Books.Application.Interfaces.Repositories;

public interface IBookRepository
{
    /// <summary>
    ///  Getting all books from the database
    /// </summary>
    /// <returns></returns>
    Task<ICollection<BookEntity>> GetAllBooksAsync();
    Task<ICollection<BookEntity>> GetBooksByIds(ICollection<int> ids);
    Task<BookEntity> GetBookByIdAsync(int id);
    Task<int?> AddBookAsync(BookEntity book, ICollection<int>? authorIds);

}
