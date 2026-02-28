using Books.Application.Interfaces.Repositories;
using Books.Application.Interfaces.Services;
using Books.Domain.Entities;
using Books.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Books.Infrastructure.Services;

public class RefreshTokenService : IRefreshTokenService
{
    IRefreshTokenRepository _repository;
    public RefreshTokenService(IRefreshTokenRepository repository)
    {
        _repository = repository;
    }
    public async Task<RefreshTokenEntity> AddRefreshTokenAsync(string ipAddress)
    {
        var randomBytes = new byte[64]; // 512 біт
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        RefreshTokenEntity refreshToken = new RefreshTokenEntity
        {
            Token = Convert.ToBase64String(randomBytes),
            Expires = DateTime.UtcNow.AddDays(7),
            Created = DateTime.UtcNow,
            IpAddress = ipAddress
        };
        await _repository.AddRefreshTokenAsync(refreshToken);
        return refreshToken;

    }

    public async Task<int> ForgetRefreshTokenAsync(int refreshTokenId)
    {
        await _repository.ForgetRefreshTokenAsync(refreshTokenId);
        return refreshTokenId;
    }

    public async Task<RefreshTokenEntity?> GetRefreshTokenByUserIdAsync(int refreshTokenId)
    {
        return await _repository.GetRefreshTokenByUserIdAsync(refreshTokenId);
    }
}
