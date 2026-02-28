using Microsoft.Extensions.Options;
using PhotoBooths.Models;
using PhotoBooths.Services;
using System.Security.Claims;

namespace PhotoBooths.Tests.Services
{
    public class JwtServiceTests
    {
        private readonly JwtService _jwtService;
        private readonly JwtSettings _jwtSettings;

        public JwtServiceTests()
        {
            _jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKeyForTestingPurposesOnly123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440
            };

            var options = Options.Create(_jwtSettings);
            _jwtService = new JwtService(options);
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
        public void GenerateToken_ValidUser_ReturnsToken()
        {
            var user = CreateTestUser();

            var token = _jwtService.GenerateToken(user);

            Assert.NotNull(token);
            Assert.NotEmpty(token);
            Assert.Contains(".", token);
        }

        [Fact]
        public void ValidateToken_ValidToken_ReturnsClaimsPrincipal()
        {
            var user = CreateTestUser();
            var token = _jwtService.GenerateToken(user);

            var principal = _jwtService.ValidateToken(token);

            Assert.NotNull(principal);
            Assert.Equal(user.UserId.ToString(), principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Assert.Equal(user.Email, principal.FindFirst(ClaimTypes.Email)?.Value);
            Assert.Contains(principal.Claims, c => c.Type == ClaimTypes.Role && c.Value == "CUSTOMER");
        }

        [Fact]
        public void ValidateToken_InvalidToken_ReturnsNull()
        {
            var invalidToken = "invalid.token.here";

            var principal = _jwtService.ValidateToken(invalidToken);

            Assert.Null(principal);
        }

        [Fact]
        public void ValidateToken_TokenWithWrongIssuer_ReturnsNull()
        {
            var differentSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKeyForTestingPurposesOnly123456",
                Issuer = "DifferentIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440
            };
            var differentJwtService = new JwtService(Options.Create(differentSettings));
            var user = CreateTestUser();
            var token = differentJwtService.GenerateToken(user);

            var principal = _jwtService.ValidateToken(token);

            Assert.Null(principal);
        }

        [Fact]
        public void GenerateRefreshToken_ValidUser_ReturnsToken()
        {
            var user = CreateTestUser();

            var refreshToken = _jwtService.GenerateRefreshToken(user);

            Assert.NotNull(refreshToken);
            Assert.NotEmpty(refreshToken);
            Assert.Contains(".", refreshToken);
        }

        [Fact]
        public void ValidateRefreshToken_ValidRefreshToken_ReturnsClaimsPrincipal()
        {
            var user = CreateTestUser();
            var refreshToken = _jwtService.GenerateRefreshToken(user);

            var principal = _jwtService.ValidateRefreshToken(refreshToken);

            Assert.NotNull(principal);
            Assert.Equal(user.UserId.ToString(), principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            Assert.Equal(user.Email, principal.FindFirst(ClaimTypes.Email)?.Value);
            Assert.Equal("refresh", principal.FindFirst("token_type")?.Value);
        }

        [Fact]
        public void ValidateRefreshToken_AccessToken_ReturnsNull()
        {
            var user = CreateTestUser();
            var accessToken = _jwtService.GenerateToken(user);

            var principal = _jwtService.ValidateRefreshToken(accessToken);

            Assert.Null(principal);
        }

        [Fact]
        public void ValidateRefreshToken_InvalidToken_ReturnsNull()
        {
            var invalidToken = "invalid.refresh.token";

            var principal = _jwtService.ValidateRefreshToken(invalidToken);

            Assert.Null(principal);
        }

        [Fact]
        public void IsTokenExpired_ValidToken_ReturnsFalse()
        {
            var user = CreateTestUser();
            var token = _jwtService.GenerateToken(user);

            var isExpired = _jwtService.IsTokenExpired(token);

            Assert.False(isExpired);
        }

        [Fact]
        public void IsTokenExpired_FutureToken_ReturnsFalse()
        {
            var user = CreateTestUser();
            var token = _jwtService.GenerateToken(user);

            var isExpired = _jwtService.IsTokenExpired(token);

            Assert.False(isExpired);
        }

        [Fact]
        public void IsTokenExpired_InvalidToken_ReturnsTrue()
        {
            var invalidToken = "invalid.token.here";

            var isExpired = _jwtService.IsTokenExpired(invalidToken);

            Assert.True(isExpired);
        }

        [Fact]
        public void GenerateToken_UserWithMultipleRoles_IncludesAllRoles()
        {
            var user = CreateTestUser();
            user.Roles = [PhotoBooths.Enum.RoleName.CUSTOMER, PhotoBooths.Enum.RoleName.ADMINISTRATOR];

            var token = _jwtService.GenerateToken(user);
            var principal = _jwtService.ValidateToken(token);

            Assert.NotNull(principal);
            var roleClaims = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            Assert.Contains("CUSTOMER", roleClaims);
            Assert.Contains("ADMINISTRATOR", roleClaims);
        }
    }
}
