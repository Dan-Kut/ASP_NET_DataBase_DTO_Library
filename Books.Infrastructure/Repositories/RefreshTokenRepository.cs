using Books.Application.Interfaces.Repositories;
using Books.Domain.Entities;
using Books.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly LibraryDbContext _context;
    public RefreshTokenRepository(LibraryDbContext context)
    {
        _context = context;
    }
    public async Task<int> AddRefreshTokenAsync(RefreshTokenEntity refreshToken)
    {
        if (refreshToken != null)
        {
            refreshToken.Created = DateTime.UtcNow;
            _context.RefreshTokens.Add(refreshToken);
            _context.SaveChanges();
        }
        else 
            throw new ArgumentNullException(nameof(refreshToken));

        return refreshToken.Id;
    }

    public async Task<int> ForgetRefreshTokenAsync(int refreshTokenId)
    {
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == refreshTokenId);
        if (token != null)
        {
            token.Expires = DateTime.UtcNow;
            _context.RefreshTokens.Update(token);
            return await _context.SaveChangesAsync();
        }
        else
            throw new Exception("Refresh token not found");
    }

    public async Task<RefreshTokenEntity?> GetRefreshTokenByUserIdAsync(int refreshTokenId)
    {
        var token = await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Id == refreshTokenId);
        if (token != null)
        {
            return token;
        }
        else
            throw new Exception("Refresh token not found");
    }
}
