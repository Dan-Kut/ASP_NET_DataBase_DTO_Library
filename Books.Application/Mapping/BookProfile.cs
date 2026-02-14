using AutoMapper;
using Books.Application.DTOs.BookDTOs;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Mapping;

public class BookProfile : Profile
{
    public BookProfile()
    {
        CreateMap<BookCreateDTO, BookEntity>().ForMember(dest => dest.Authors, opt => opt.Ignore());

        CreateMap<BookEntity, BookReadDTO>()
            .ForMember(dest => dest.AuthorsId, opt => opt.MapFrom(src => src.Authors.Select(a => a.Id)));
    }
}
