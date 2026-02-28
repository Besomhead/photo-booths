using Microsoft.Extensions.DependencyInjection;
using PhotoBooths.Models;
using PhotoBooths.Services;

namespace PhotoBooths.Tests.Services
{
    public class ConfigurationValidationServiceTests
    {
        private IServiceProvider CreateServiceProvider(JwtSettings jwtSettings)
        {
            var services = new ServiceCollection();
            services.Configure<JwtSettings>(options =>
            {
                options.SecretKey = jwtSettings.SecretKey;
                options.Issuer = jwtSettings.Issuer;
                options.Audience = jwtSettings.Audience;
                options.ExpirationMinutes = jwtSettings.ExpirationMinutes;
                options.RefreshTokenExpirationMinutes = jwtSettings.RefreshTokenExpirationMinutes;
                options.CookieName = jwtSettings.CookieName;
                options.RefreshCookieName = jwtSettings.RefreshCookieName;
            });
            return services.BuildServiceProvider();
        }

        [Fact]
        public void ValidateJwtSettings_ValidSettings_DoesNotThrow()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Record.Exception(() => ConfigurationValidationService.ValidateJwtSettings(serviceProvider));

            Assert.Null(exception);
        }

        [Fact]
        public void ValidateJwtSettings_SecretKeyTooShort_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "Short!Key",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT SecretKey must be at least 32 characters long", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_SecretKeyWithoutSpecialCharacters_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVeryLongSecretKeyButNoSpecialChars123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT SecretKey should contain special characters", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_EmptySecretKey_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_MissingIssuer_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_MissingAudience_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_InvalidExpirationMinutes_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 0,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_InvalidRefreshTokenExpirationMinutes_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 0,
                CookieName = "jwt",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_MissingCookieName_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "",
                RefreshCookieName = "refresh_jwt"
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }

        [Fact]
        public void ValidateJwtSettings_MissingRefreshCookieName_ThrowsInvalidOperationException()
        {
            var jwtSettings = new JwtSettings
            {
                SecretKey = "ThisIsAVerySecureSecretKey!@#$%^&*()123456",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60,
                RefreshTokenExpirationMinutes = 1440,
                CookieName = "jwt",
                RefreshCookieName = ""
            };
            var serviceProvider = CreateServiceProvider(jwtSettings);

            var exception = Assert.Throws<InvalidOperationException>(
                () => ConfigurationValidationService.ValidateJwtSettings(serviceProvider)
            );

            Assert.Contains("JWT configuration validation failed", exception.Message);
        }
    }
}
