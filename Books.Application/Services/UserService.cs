using AutoMapper;
using Books.Application.DTOs.UserDTOs;
using Books.Application.Interfaces.Helpers;
using Books.Application.Interfaces.Repositories;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IJwtService _jwtService;
    private readonly IHashHelper _hashHelper;
    private readonly ICachingService _cacheService;

    public UserService(IUserRepository userRepository, IMapper mapper, IJwtService jwtService, IHashHelper hashHelper, ICachingService cacheService)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _jwtService = jwtService;
        _hashHelper = hashHelper;
        _cacheService = cacheService;
    }
    public async Task<string> CreateUserAsync(UserCreateDTO dto)
    {
        if(await _cacheService.GetAsync<ICollection<UserReadDTO>>("Users")!=null)
        {
            await _cacheService.RemoveAsync("Users");
        }
        var entity = _mapper.Map<UserEntity>(dto);
        return await _userRepository.AddUserAsync(entity, dto.Password);
    }

    public async Task<ICollection<UserReadDTO>> GetAllUsersAsync()
    {
        var cache = await _cacheService.GetAsync<ICollection<UserReadDTO>>("Users");
        if (cache != null)
        {
            return cache;
        }
        else 
        {
            var users = await _userRepository.GetAllUsersAsync();
            if(users == null)
                return null;
            cache = _mapper.Map<ICollection<UserReadDTO>>(users);
            await _cacheService.SetAsync("Users", cache, null);
        }
        return cache;
    }
    public async Task<UserReadDTO?> GetUserByEmailAsync(string email)
    {
        var user = await _userRepository.GetUserByEmailAsync(email);
        if (user == null) return null;

        return _mapper.Map<UserReadDTO>(user);
    }

    public async Task<string> LoginAsync(UserLoginDTO dto)
    {
        // Чи існує користувач з таким email
        var user = await _userRepository.GetUserByEmailAsync(dto.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Невірний email або пароль");
        }

        // Перевірка валідності пароля
        if (!_hashHelper.IsValidPassword(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Неверный логин или пароль");

        }
        if (!user.IsActive)
        {
            throw new UnauthorizedAccessException("Користувача заблоковано");

        }

        // Генеруємо JWT токен для авторизованого користувача
        var token = _jwtService.GenerateAccessToken(dto, user.Role.ToString());

        // Повертаємо токен
        return token;
    }
}
