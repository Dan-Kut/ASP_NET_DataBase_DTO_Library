using Books.Application.Interfaces.Services;
using Books.Infrastructure.Data;
using Books.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Books.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthenticationController(IRefreshTokenService _refreshTokenService, LibraryDbContext _context): ControllerBase
{
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        // 1. Беремо токен з cookie
        var token = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(token)) 
            return Unauthorized(); 
        //2. Шукаємо токен у базі разом із користувачем
        var refreshToken = await _context.RefreshTokens.Include(rt => rt.User).FirstOrDefaultAsync(rt => rt.Token == token);
        if (refreshToken == null || refreshToken.IsRevoked || refreshToken.Expires < DateTime.UtcNow)
            return Unauthorized();
        var user = refreshToken.User;// Наш користувач! З БД по токену дістали 
        // 3. Генеруємо новий access token
        var newAccessToken = JwtService.GenerateAccessToken(user.Email, user.Role.ToString());
        // 4. Генеруємо новий refresh token
        var newRefreshToken = _jwtService.GenerateRefreshToken(); 
        newRefreshToken.UserId = user.Id; 
        // 5. Відкликаємо старий токен
        refreshToken.IsRevoked = true; 
        // 6. Додаємо новий токен до користувача
        user.RefreshTokens.Add(newRefreshToken);
        await _context.SaveChangesAsync();
        // 7. Встановлюємо новий refresh token у cookie
        SetRefreshTokenCookie(newRefreshToken);
        return Ok(new { accessToken = newAccessToken });
    }
}
