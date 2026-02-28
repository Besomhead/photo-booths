using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using PhotoBooths.Controllers;
using PhotoBooths.DTO;
using PhotoBooths.DTO.Request;
using PhotoBooths.Exceptions;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using System.Security.Claims;

namespace PhotoBooths.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<IJwtService> _jwtServiceMock;
        private readonly JwtSettings _jwtSettings;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _jwtServiceMock = new Mock<IJwtService>();
            _jwtSettings = new JwtSettings
            {
                SecretKey = "TestSecretKeyForUnitTesting123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };

            var options = Options.Create(_jwtSettings);
            _controller = new AuthController(_authServiceMock.Object, _jwtServiceMock.Object, options);

            var httpContext = new DefaultHttpContext();
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };
        }

        private void SetRequestCookie(string key, string value)
        {
            var cookieCollection = new Dictionary<string, string> { { key, value } };
            var requestCookies = new TestRequestCookieCollection(cookieCollection);
            _controller.HttpContext.Request.Cookies = requestCookies;
        }

        private class TestRequestCookieCollection : IRequestCookieCollection
        {
            private readonly Dictionary<string, string> _cookies;

            public TestRequestCookieCollection(Dictionary<string, string> cookies)
            {
                _cookies = cookies;
            }

            public string? this[string key] => _cookies.TryGetValue(key, out var value) ? value : null;

            public int Count => _cookies.Count;

            public ICollection<string> Keys => _cookies.Keys;

            public bool ContainsKey(string key) => _cookies.ContainsKey(key);

            public IEnumerator<KeyValuePair<string, string>> GetEnumerator() => _cookies.GetEnumerator();

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => _cookies.GetEnumerator();

            public bool TryGetValue(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? value) => _cookies.TryGetValue(key, out value!);
        }

        private User CreateTestUser()
        {
            return new User
            {
                UserId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Password = "hashedpassword",
                PhoneNumber = "1234567890",
                Address = "123 Test St",
                Roles = [PhotoBooths.Enum.RoleName.CUSTOMER],
                IsActive = true
            };
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithAuthResponse()
        {
            var request = new LoginRequest { Email = "john.doe@example.com", Password = "password123" };
            var user = CreateTestUser();
            var token = "test.jwt.token";
            var refreshToken = "test.refresh.token";

            _authServiceMock.Setup(s => s.ValidateCredentialsAsync(request.Email, request.Password))
                .ReturnsAsync(user);
            _jwtServiceMock.Setup(s => s.GenerateToken(user)).Returns(token);
            _jwtServiceMock.Setup(s => s.GenerateRefreshToken(user)).Returns(refreshToken);

            var result = await _controller.Login(request);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponse>(okResult.Value);
            Assert.Equal(token, response.Token);
            Assert.Equal(refreshToken, response.RefreshToken);
            Assert.Equal(user.Email, response.User.Email);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ThrowsUnauthorizedException()
        {
            var request = new LoginRequest { Email = "invalid@example.com", Password = "wrongpassword" };

            _authServiceMock.Setup(s => s.ValidateCredentialsAsync(request.Email, request.Password))
                .ThrowsAsync(new UnauthorizedException("Invalid email or password"));

            await Assert.ThrowsAsync<UnauthorizedException>(() => _controller.Login(request));
        }

        [Fact]
        public void Logout_ReturnsOkWithMessage()
        {
            var result = _controller.Logout();

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task RefreshToken_ValidRefreshToken_ReturnsOkWithNewTokens()
        {
            var user = CreateTestUser();
            var oldRefreshToken = "old.refresh.token";
            var newToken = "new.jwt.token";
            var newRefreshToken = "new.refresh.token";

            SetRequestCookie(_jwtSettings.RefreshCookieName, oldRefreshToken);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("token_type", "refresh")
            };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            _jwtServiceMock.Setup(s => s.ValidateRefreshToken(oldRefreshToken)).Returns(principal);
            _authServiceMock.Setup(s => s.GetUserByEmailAsync(user.Email)).ReturnsAsync(user);
            _jwtServiceMock.Setup(s => s.GenerateToken(user)).Returns(newToken);
            _jwtServiceMock.Setup(s => s.GenerateRefreshToken(user)).Returns(newRefreshToken);

            var result = await _controller.RefreshToken();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthResponse>(okResult.Value);
            Assert.Equal(newToken, response.Token);
            Assert.Equal(newRefreshToken, response.RefreshToken);
        }

        [Fact]
        public async Task RefreshToken_NoRefreshToken_ReturnsUnauthorized()
        {
            var result = await _controller.RefreshToken();

            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var errorResponse = Assert.IsType<ErrorResponse>(unauthorizedResult.Value);
            Assert.Equal("Refresh token not found", errorResponse.Message);
        }

        [Fact]
        public async Task RefreshToken_InvalidRefreshToken_ReturnsUnauthorized()
        {
            var invalidRefreshToken = "invalid.refresh.token";

            SetRequestCookie(_jwtSettings.RefreshCookieName, invalidRefreshToken);

            _jwtServiceMock.Setup(s => s.ValidateRefreshToken(invalidRefreshToken)).Returns((ClaimsPrincipal?)null);

            var result = await _controller.RefreshToken();

            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var errorResponse = Assert.IsType<ErrorResponse>(unauthorizedResult.Value);
            Assert.Equal("Invalid refresh token", errorResponse.Message);
        }

        [Fact]
        public async Task RefreshToken_InactiveUser_ThrowsForbiddenException()
        {
            var user = CreateTestUser();
            user.IsActive = false;
            var refreshToken = "valid.refresh.token";

            SetRequestCookie(_jwtSettings.RefreshCookieName, refreshToken);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("token_type", "refresh")
            };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);

            _jwtServiceMock.Setup(s => s.ValidateRefreshToken(refreshToken)).Returns(principal);
            _authServiceMock.Setup(s => s.GetUserByEmailAsync(user.Email)).ReturnsAsync(user);

            await Assert.ThrowsAsync<ForbiddenException>(() => _controller.RefreshToken());
        }
    }
}
