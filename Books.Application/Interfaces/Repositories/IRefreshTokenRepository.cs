using Books.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    public Task<int> AddRefreshTokenAsync(RefreshTokenEntity refreshToken);
    public Task<int> ForgetRefreshTokenAsync(int refreshTokenId);
    public Task<RefreshTokenEntity?> GetRefreshTokenByUserIdAsync(int refreshTokenId);
}
