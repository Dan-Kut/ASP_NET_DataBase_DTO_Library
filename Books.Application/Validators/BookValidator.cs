using Books.Application.DTOs.BookDTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Validators;

public class BookValidator : AbstractValidator<BookCreateDTO>
{
    public BookValidator()
    {
        RuleFor(book => book.Title)
        .NotEmpty().WithMessage("Title is required")
        .MaximumLength(100).WithMessage("Max length is 100");

        RuleFor(book => book.Year)
            .NotEmpty().WithMessage("Year is required")
            .InclusiveBetween(1500, DateTime.Now.Year).WithMessage($"Year must be between 1500 and {DateTime.Now.Year}");

        RuleFor(book => book.AuthorsId)
            .NotEmpty().WithMessage("At least one author is required");


        RuleFor(book => book.GenreId)
            .NotEmpty().WithMessage("Genre is required");
    }
}

//using FluentValidation;
//using System;

//public class BookValidator : AbstractValidator<CreateBookDto>
//{
//    public BookValidator()
//    {
//        // Назва: не порожня, &#1084;акси&#1084;у&#1084; 200 си&#1084;волів
//        RuleFor(book => book.Title)
//            .NotEmpty().WithMessage("Назва книги обов'язкова")
//            .MaximumLength(200).WithMessage("Назва не &#1084;оже бути довшою за 200 си&#1084;волів");

//        // Автор: обов'язкове поле
//        RuleFor(book => book.Author)
//            .NotEmpty().WithMessage("Вкажіть автора книги");

//        // ISBN: перевірка за допо&#1084;огою регулярного виразу (Regex)
//        RuleFor(book => book.ISBN)
//            .NotEmpty()
//            .Matches(@"^\d{3}-\d{10}$").WithMessage("ISBN &#1084;ає бути у фор&#1084;аті '000-0000000000'");

//        // Ціна: &#1084;ає бути додатною
//        RuleFor(book => book.Price)
//            .GreaterThan(0).WithMessage("Ціна &#1084;ає бути більшою за 0");

//        // Рік видання: не &#1084;оже бути в &#1084;айбутньо&#1084;у
//        RuleFor(book => book.PublishYear)
//            .InclusiveBetween(1500, DateTime.Now.Year)
//            .WithMessage($"Рік видання &#1084;ає бути &#1084;іж 1500 та {DateTime.Now.Year}");
//    }
//}
