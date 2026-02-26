using AutoMapper;
using Books.Application.DTOs.UserDTOs;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Mapping;

public class UserProfile:Profile
{
    public UserProfile()
    {
        CreateMap<UserCreateDTO, UserEntity>();
        CreateMap<UserEntity, UserReadDTO>().ForMember(dest => dest.Role, opt => opt.MapFrom(
            src => src.Role.ToString()));
    }
}
