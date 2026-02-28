using PhotoBooths.Services;

namespace PhotoBooths.Tests.Services
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _passwordService;

        public PasswordServiceTests()
        {
            _passwordService = new PasswordService();
        }

        [Fact]
        public void HashPassword_ValidPassword_ReturnsHashedPassword()
        {
            var password = "TestPassword123!";

            var hashedPassword = _passwordService.HashPassword(password);

            Assert.NotNull(hashedPassword);
            Assert.NotEqual(password, hashedPassword);
            Assert.StartsWith("$2", hashedPassword);
        }

        [Fact]
        public void HashPassword_NullPassword_ThrowsArgumentException()
        {
            var exception = Assert.Throws<ArgumentException>(() => _passwordService.HashPassword(null!));
            Assert.Equal("Password cannot be null or empty (Parameter 'password')", exception.Message);
        }

        [Fact]
        public void HashPassword_EmptyPassword_ThrowsArgumentException()
        {
            var exception = Assert.Throws<ArgumentException>(() => _passwordService.HashPassword(""));
            Assert.Equal("Password cannot be null or empty (Parameter 'password')", exception.Message);
        }

        [Fact]
        public void VerifyPassword_CorrectPassword_ReturnsTrue()
        {
            var password = "TestPassword123!";
            var hashedPassword = _passwordService.HashPassword(password);

            var result = _passwordService.VerifyPassword(password, hashedPassword);

            Assert.True(result);
        }

        [Fact]
        public void VerifyPassword_IncorrectPassword_ReturnsFalse()
        {
            var password = "TestPassword123!";
            var wrongPassword = "WrongPassword456!";
            var hashedPassword = _passwordService.HashPassword(password);

            var result = _passwordService.VerifyPassword(wrongPassword, hashedPassword);

            Assert.False(result);
        }

        [Fact]
        public void VerifyPassword_NullPassword_ThrowsArgumentException()
        {
            var hashedPassword = _passwordService.HashPassword("TestPassword123!");

            var exception = Assert.Throws<ArgumentException>(() => _passwordService.VerifyPassword(null!, hashedPassword));
            Assert.Equal("Password cannot be null or empty (Parameter 'password')", exception.Message);
        }

        [Fact]
        public void VerifyPassword_NullHashedPassword_ThrowsArgumentException()
        {
            var exception = Assert.Throws<ArgumentException>(() => _passwordService.VerifyPassword("TestPassword123!", null!));
            Assert.Equal("Hashed password cannot be null or empty (Parameter 'hashedPassword')", exception.Message);
        }

        [Fact]
        public void VerifyPassword_InvalidHashedPassword_ReturnsFalse()
        {
            var result = _passwordService.VerifyPassword("TestPassword123!", "invalid_hash");

            Assert.False(result);
        }

        [Fact]
        public void HashPassword_SamePasswordTwice_GeneratesDifferentHashes()
        {
            var password = "TestPassword123!";

            var hash1 = _passwordService.HashPassword(password);
            var hash2 = _passwordService.HashPassword(password);

            Assert.NotEqual(hash1, hash2);
            Assert.True(_passwordService.VerifyPassword(password, hash1));
            Assert.True(_passwordService.VerifyPassword(password, hash2));
        }
    }
}
