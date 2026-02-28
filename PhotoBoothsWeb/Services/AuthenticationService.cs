using PhotoBoothsWeb.Models;
using System.Text.Json;

namespace PhotoBoothsWeb.Services
{
    public class AuthenticationService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthenticationService> _logger;
        private const string AuthTokenCookieName = "PhotoBoothsAuth";
        private const string RefreshTokenCookieName = "PhotoBoothsRefresh";
        private const string UserDataCookieName = "PhotoBoothsUser";

        public AuthenticationService(IHttpContextAccessor httpContextAccessor, ILogger<AuthenticationService> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public void SetAuthenticationData(AuthResponse authResponse)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return;

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7)
            };

            try
            {
                context.Response.Cookies.Append(AuthTokenCookieName, authResponse.Token, cookieOptions);
                context.Response.Cookies.Append(RefreshTokenCookieName, authResponse.RefreshToken, cookieOptions);
                context.Response.Cookies.Append(UserDataCookieName, JsonSerializer.Serialize(authResponse.User), cookieOptions);

                context.Session.SetString("AuthToken", authResponse.Token);
                context.Session.SetString("RefreshToken", authResponse.RefreshToken);
                context.Session.SetString("UserData", JsonSerializer.Serialize(authResponse.User));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting authentication data");
            }
        }

        public AuthData? GetAuthenticationData()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return null;

            try
            {
                var sessionToken = context.Session.GetString("AuthToken");
                var sessionRefreshToken = context.Session.GetString("RefreshToken");
                var sessionUserData = context.Session.GetString("UserData");

                if (!string.IsNullOrEmpty(sessionToken) && !string.IsNullOrEmpty(sessionUserData))
                {
                    var userData = JsonSerializer.Deserialize<UserDto>(sessionUserData);
                    return new AuthData
                    {
                        Token = sessionToken,
                        RefreshToken = sessionRefreshToken ?? string.Empty,
                        User = userData
                    };
                }

                var cookieToken = context.Request.Cookies[AuthTokenCookieName];
                var cookieRefreshToken = context.Request.Cookies[RefreshTokenCookieName];
                var cookieUserData = context.Request.Cookies[UserDataCookieName];

                if (!string.IsNullOrEmpty(cookieToken) && !string.IsNullOrEmpty(cookieUserData))
                {
                    var userData = JsonSerializer.Deserialize<UserDto>(cookieUserData);

                    context.Session.SetString("AuthToken", cookieToken);
                    context.Session.SetString("RefreshToken", cookieRefreshToken ?? string.Empty);
                    context.Session.SetString("UserData", cookieUserData);

                    return new AuthData
                    {
                        Token = cookieToken,
                        RefreshToken = cookieRefreshToken ?? string.Empty,
                        User = userData
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting authentication data");
            }

            return null;
        }

        public void ClearAuthenticationData()
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return;

            try
            {
                context.Response.Cookies.Delete(AuthTokenCookieName);
                context.Response.Cookies.Delete(RefreshTokenCookieName);
                context.Response.Cookies.Delete(UserDataCookieName);

                context.Session.Clear();

                _logger.LogDebug("Authentication data cleared");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing authentication data");
            }
        }

        public void UpdateAuthenticationData(AuthResponse authResponse)
        {
            SetAuthenticationData(authResponse);
        }
    }

    public class AuthData
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public UserDto? User { get; set; }
    }
}