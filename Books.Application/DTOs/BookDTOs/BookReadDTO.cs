using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.DTOs.BookDTOs;

public class BookReadDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public int GenreId { get; set; }
    public ICollection<int>? AuthorsId { get; set; }
    public DateTime CreatedAt { get;}
    public BookReadDTO() { }
    public BookReadDTO(BookEntity book)
    {
        Id = book.Id;
        Title = book.Title;
        Year = book.Year;
        GenreId = book.GenreId;
        AuthorsId = book.Authors == null ? [] : book.Authors.Select(author => author.Id).ToList();
    }

}