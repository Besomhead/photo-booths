using System.ComponentModel.DataAnnotations;

namespace PhotoBooths.Models
{
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        [Required(ErrorMessage = "JWT SecretKey is required")]
        [MinLength(32, ErrorMessage = "JWT SecretKey must be at least 32 characters long")]
        public string SecretKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "JWT Issuer is required")]
        public string Issuer { get; set; } = string.Empty;

        [Required(ErrorMessage = "JWT Audience is required")]
        public string Audience { get; set; } = string.Empty;

        [Range(1, 43200, ErrorMessage = "JWT ExpirationMinutes must be between 1 and 43200 (30 days)")]
        public int ExpirationMinutes { get; set; } = 1440;

        [Range(1, 525600, ErrorMessage = "JWT RefreshTokenExpirationMinutes must be between 1 and 525600 (1 year)")]
        public int RefreshTokenExpirationMinutes { get; set; } = 10080;

        [Required(ErrorMessage = "JWT CookieName is required")]
        public string CookieName { get; set; } = "jwt";

        [Required(ErrorMessage = "JWT RefreshCookieName is required")]
        public string RefreshCookieName { get; set; } = "refresh_jwt";
    }
}