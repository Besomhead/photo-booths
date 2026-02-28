using PhotoBoothsWeb.Models;
using System.Net;
using System.Text;
using System.Text.Json;

namespace PhotoBoothsWeb.Services
{
    public class AuthenticationHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AuthenticationHandler> _logger;
        private readonly IConfiguration _configuration;
        private static readonly SemaphoreSlim _refreshSemaphore = new SemaphoreSlim(1, 1);
        private static DateTime _lastRefreshTime = DateTime.MinValue;
        private static readonly TimeSpan _refreshCooldown = TimeSpan.FromSeconds(5);

        public AuthenticationHandler(IHttpContextAccessor httpContextAccessor, ILogger<AuthenticationHandler> logger, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _configuration = configuration;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null)
            {
                _logger.LogError("HttpContext is null");
                return await base.SendAsync(request, cancellationToken);
            }

            var token = GetToken(context);
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized && !request.RequestUri!.PathAndQuery.Contains("/auth/"))
            {
                var refreshToken = GetRefreshToken(context);
                if (!string.IsNullOrEmpty(refreshToken))
                {
                    var timeSinceLastRefresh = DateTime.UtcNow - _lastRefreshTime;
                    if (timeSinceLastRefresh < _refreshCooldown)
                    {
                        var retryRequest = await CloneRequestAsync(request);
                        var newToken = GetToken(context);
                        if (!string.IsNullOrEmpty(newToken))
                        {
                            retryRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newToken);
                            return await base.SendAsync(retryRequest, cancellationToken);
                        }
                    }

                    await _refreshSemaphore.WaitAsync(cancellationToken);
                    try
                    {
                        timeSinceLastRefresh = DateTime.UtcNow - _lastRefreshTime;
                        if (timeSinceLastRefresh < _refreshCooldown)
                        {
                            var retryRequest = await CloneRequestAsync(request);
                            var newToken = GetToken(context);
                            if (!string.IsNullOrEmpty(newToken))
                            {
                                retryRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newToken);
                                return await base.SendAsync(retryRequest, cancellationToken);
                            }
                        }

                        var newTokenFromRefresh = await TryRefreshTokenAsync(refreshToken, cancellationToken);
                        if (!string.IsNullOrEmpty(newTokenFromRefresh))
                        {
                            _lastRefreshTime = DateTime.UtcNow;
                            var newRequest = await CloneRequestAsync(request);
                            newRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newTokenFromRefresh);
                            response = await base.SendAsync(newRequest, cancellationToken);
                        }
                        else
                        {
                            _logger.LogWarning("Token refresh failed");
                            ClearAuthData(context);
                            context.Response.Redirect("/Login");
                        }
                    }
                    finally
                    {
                        _refreshSemaphore.Release();
                    }
                }
                else
                {
                    ClearAuthData(context);
                    context.Response.Redirect("/Login");
                }
            }

            return response;
        }

        private async Task<HttpRequestMessage> CloneRequestAsync(HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri);

            if (request.Content != null)
            {
                var content = await request.Content.ReadAsStringAsync();
                clone.Content = new StringContent(content, Encoding.UTF8, request.Content.Headers.ContentType?.MediaType ?? "application/json");
            }

            foreach (var header in request.Headers)
            {
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);
            }

            return clone;
        }

        private string? GetToken(Microsoft.AspNetCore.Http.HttpContext context)
        {
            var token = context.Session.GetString("AuthToken");
            if (string.IsNullOrEmpty(token))
            {
                token = context.Request.Cookies["PhotoBoothsAuth"];
            }
            return token;
        }

        private string? GetRefreshToken(Microsoft.AspNetCore.Http.HttpContext context)
        {
            var refreshToken = context.Session.GetString("RefreshToken");
            if (string.IsNullOrEmpty(refreshToken))
            {
                refreshToken = context.Request.Cookies["PhotoBoothsRefresh"];
            }
            return refreshToken;
        }

        private async Task<string?> TryRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            try
            {
                var baseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7189";
                using var httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };

                httpClient.DefaultRequestHeaders.Add("X-Refresh-Token", $"Refresh {refreshToken}");

                var response = await httpClient.PostAsync("auth/refresh", null, cancellationToken);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                    var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseJson, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

                    if (authResponse != null)
                    {
                        UpdateAuthData(authResponse);
                        return authResponse.Token;
                    }
                }
                else
                {
                    _logger.LogWarning("Token refresh failed with status {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to refresh token");
            }

            return null;
        }

        private void UpdateAuthData(AuthResponse authResponse)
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

            context.Response.Cookies.Append("PhotoBoothsAuth", authResponse.Token, cookieOptions);
            context.Response.Cookies.Append("PhotoBoothsRefresh", authResponse.RefreshToken, cookieOptions);
            context.Response.Cookies.Append("PhotoBoothsUser", JsonSerializer.Serialize(authResponse.User), cookieOptions);

            context.Session.SetString("AuthToken", authResponse.Token);
            context.Session.SetString("RefreshToken", authResponse.RefreshToken);
            context.Session.SetString("UserData", JsonSerializer.Serialize(authResponse.User));
        }

        private void ClearAuthData(Microsoft.AspNetCore.Http.HttpContext context)
        {
            context.Response.Cookies.Delete("PhotoBoothsAuth");
            context.Response.Cookies.Delete("PhotoBoothsRefresh");
            context.Response.Cookies.Delete("PhotoBoothsUser");
            context.Session.Clear();
        }
    }
}
