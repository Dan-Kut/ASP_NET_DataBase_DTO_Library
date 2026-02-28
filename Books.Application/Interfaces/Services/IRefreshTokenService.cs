using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces.Services;

public interface IRefreshTokenService
{
    public Task<RefreshTokenEntity> AddRefreshTokenAsync(string ipAddress);
    public Task<int> ForgetRefreshTokenAsync(int refreshTokenId);
    public Task<RefreshTokenEntity?> GetRefreshTokenByUserIdAsync(int refreshTokenId);
}
