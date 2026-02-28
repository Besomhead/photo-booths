using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Exceptions;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;

namespace PhotoBooths.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : BaseController
    {
        private const string RefreshTokenHeaderName = "X-Refresh-Token";

        private readonly IAuthService _authService;
        private readonly IJwtService _jwtService;
        private readonly JwtSettings _jwtSettings;

        public AuthController(IAuthService authService, IJwtService jwtService, IOptions<JwtSettings> jwtSettings)
        {
            _authService = authService;
            _jwtService = jwtService;
            _jwtSettings = jwtSettings.Value;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _authService.ValidateCredentialsAsync(request.Email, request.Password);

            var token = _jwtService.GenerateToken(user!);
            var refreshToken = _jwtService.GenerateRefreshToken(user!);

            Response.Cookies.Append(_jwtSettings.CookieName, token, CreateCookieOptions(_jwtSettings.ExpirationMinutes));
            Response.Cookies.Append(_jwtSettings.RefreshCookieName, refreshToken, CreateCookieOptions(_jwtSettings.RefreshTokenExpirationMinutes));

            return Ok(new AuthResponse
            {
                User = new UserDto(
                    user!.UserId,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    "",
                    user.PhoneNumber,
                    user.Address,
                    user.Roles.Select(r => r.ToString()).ToList()
                ),
                Token = token,
                RefreshToken = refreshToken
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            Response.Cookies.Delete(_jwtSettings.CookieName);
            Response.Cookies.Delete(_jwtSettings.RefreshCookieName);
            return Ok(new { Message = "Logged out successfully" });
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(
            [FromHeader(Name = RefreshTokenHeaderName)] string? refreshHeader = null)
        {
            var refreshToken = Request.Cookies[_jwtSettings.RefreshCookieName];

            if (string.IsNullOrEmpty(refreshToken))
            {
                var refreshHeaderValue = refreshHeader ?? Request.Headers[RefreshTokenHeaderName].FirstOrDefault();
                if (!string.IsNullOrEmpty(refreshHeaderValue) && refreshHeaderValue.StartsWith("Refresh ", StringComparison.OrdinalIgnoreCase))
                {
                    refreshToken = refreshHeaderValue.Substring("Refresh ".Length).Trim();
                }
            }

            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new ErrorResponse { Message = "Refresh token not found" });
            }

            var principal = _jwtService.ValidateRefreshToken(refreshToken);
            if (principal == null)
            {
                return Unauthorized(new ErrorResponse { Message = "Invalid refresh token" });
            }

            var userIdClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ErrorResponse { Message = "Invalid refresh token" });
            }

            var emailClaim = principal.FindFirst(System.Security.Claims.ClaimTypes.Email);
            if (emailClaim == null)
            {
                return Unauthorized(new ErrorResponse { Message = "Invalid refresh token" });
            }

            var user = await _authService.GetUserByEmailAsync(emailClaim.Value);
            if (user == null)
            {
                throw new UnauthorizedException("User not found");
            }

            if (!user.IsActive)
            {
                throw new ForbiddenException("User account is inactive");
            }

            var newToken = _jwtService.GenerateToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken(user);

            Response.Cookies.Append(_jwtSettings.CookieName, newToken, CreateCookieOptions(_jwtSettings.ExpirationMinutes));
            Response.Cookies.Append(_jwtSettings.RefreshCookieName, newRefreshToken, CreateCookieOptions(_jwtSettings.RefreshTokenExpirationMinutes));

            return Ok(new AuthResponse
            {
                User = new UserDto(
                    user.UserId,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    "",
                    user.PhoneNumber,
                    user.Address,
                    user.Roles.Select(r => r.ToString()).ToList()
                ),
                Token = newToken,
                RefreshToken = newRefreshToken
            });
        }

        private CookieOptions CreateCookieOptions(int expirationMinutes)
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(expirationMinutes)
            };
        }
    }
}