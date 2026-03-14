using AutoMapper;
using Books.Application.DTOs.AuthorDTOs;
using Books.Application.Interfaces.Repositories;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IMapper _mapper;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICachingService _cacheService;
    public AuthorService(IMapper mapper, IAuthorRepository authorRepository, ICachingService cachingService)
    {
        _mapper = mapper;
        _authorRepository = authorRepository;
        _cacheService = cachingService;
    }
    public async Task<int?> CreateAuthorAsync(AuthorCreateDTO dto, CancellationToken cancellationToken)
    {
        if (await _cacheService.GetAsync<ICollection<AuthorReadDTO>>("Authors") != null)
        {
            await _cacheService.RemoveAsync("Authors");
        }
        var authorEntity = _mapper.Map<AuthorEntity>(dto);
        return await _authorRepository.AddAuthorAsync(authorEntity, cancellationToken);
    }

    public async Task<ICollection<AuthorReadDTO>> GetAllAuthorsAsync(CancellationToken cancellationToken)
    {
        var cache = await _cacheService.GetAsync<ICollection<AuthorReadDTO>>("Authors");
        if (cache == null)
        {
            var authors = await _authorRepository.GetAllAuthorsAsync(cancellationToken);
            if (authors == null)
                return null;
            cache = _mapper.Map<ICollection<AuthorReadDTO>>(authors)    ;
            await _cacheService.SetAsync<ICollection<AuthorReadDTO>>("Authors", cache, null);
        }
        return cache;    
    }

    public async Task<AuthorReadDTO?> GetAuthorByIdAsync(int id)
    {
        return _mapper.Map<AuthorReadDTO>(await _authorRepository.GetAuthorByIdAsync(id));
    }
}
