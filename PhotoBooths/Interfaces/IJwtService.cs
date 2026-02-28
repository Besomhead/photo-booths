using PhotoBooths.Models;
using System.Security.Claims;

namespace PhotoBooths.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        string GenerateRefreshToken(User user);
        ClaimsPrincipal? ValidateToken(string token);
        ClaimsPrincipal? ValidateRefreshToken(string refreshToken);
        bool IsTokenExpired(string token);
    }
}