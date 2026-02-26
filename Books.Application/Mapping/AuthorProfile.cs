using AutoMapper;
using Books.Application.DTOs.AuthorDTOs;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Mapping;

public class AuthorProfile : Profile
{
    public AuthorProfile()
    {
        //AuthoCreateDto - src, AuthorEntity - dest
        CreateMap<AuthorCreateDTO, AuthorEntity>();

        CreateMap<AuthorEntity, AuthorReadDTO>()
           .ForMember(dest => dest.BooksId, opt => opt.MapFrom(src => src.Books.Select(b => b.Id)));
    }
}
