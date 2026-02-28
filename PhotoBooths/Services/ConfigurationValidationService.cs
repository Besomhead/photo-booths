using Microsoft.Extensions.Options;
using PhotoBooths.Models;
using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.Services
{
    public class ConfigurationValidationService
    {
        public static void ValidateJwtSettings(IServiceProvider serviceProvider)
        {
            var jwtSettings = serviceProvider.GetRequiredService<IOptions<JwtSettings>>().Value;
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(jwtSettings);

            if (!Validator.TryValidateObject(jwtSettings, validationContext, validationResults, true))
            {
                var errors = validationResults.Select(r => r.ErrorMessage).ToList();
                throw new InvalidOperationException($"JWT configuration validation failed: {string.Join(", ", errors)}");
            }

            ValidateSecretKeyStrength(jwtSettings.SecretKey);
        }

        private static void ValidateSecretKeyStrength(string secretKey)
        {
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("JWT SecretKey cannot be null or empty");
            }

            if (secretKey.Length < 32)
            {
                throw new InvalidOperationException("JWT SecretKey must be at least 32 characters long for security");
            }

            if (secretKey.All(c => char.IsLetterOrDigit(c)))
            {
                throw new InvalidOperationException("JWT SecretKey should contain special characters for better security");
            }
        }
    }
}