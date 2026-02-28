using Moq;
using PhotoBooths.Exceptions;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;
using PhotoBooths.Services;

namespace PhotoBooths.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IPasswordService> _passwordServiceMock;
        private readonly Mock<AutoMapperConfig> _mapperConfigMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _passwordServiceMock = new Mock<IPasswordService>();
            _mapperConfigMock = new Mock<AutoMapperConfig>();

            _authService = new AuthService(
                _userRepositoryMock.Object,
                _passwordServiceMock.Object,
                _mapperConfigMock.Object
            );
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
        public async Task ValidateCredentialsAsync_ValidCredentials_ReturnsUser()
        {
            var user = CreateTestUser();
            var password = "TestPassword123!";
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(user.Email))
                .ReturnsAsync(user);
            _passwordServiceMock.Setup(p => p.VerifyPassword(password, user.Password))
                .Returns(true);

            var result = await _authService.ValidateCredentialsAsync(user.Email, password);

            Assert.NotNull(result);
            Assert.Equal(user.UserId, result.UserId);
            Assert.Equal(user.Email, result.Email);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_UserNotFound_ThrowsUnauthorizedException()
        {
            var email = "nonexistent@example.com";
            var password = "TestPassword123!";
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(email))
                .ReturnsAsync((User?)null);

            var exception = await Assert.ThrowsAsync<UnauthorizedException>(
                () => _authService.ValidateCredentialsAsync(email, password)
            );

            Assert.Equal("Invalid email or password", exception.Message);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_InactiveUser_ThrowsForbiddenException()
        {
            var user = CreateTestUser();
            user.IsActive = false;
            var password = "TestPassword123!";
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var exception = await Assert.ThrowsAsync<ForbiddenException>(
                () => _authService.ValidateCredentialsAsync(user.Email, password)
            );

            Assert.Equal("User account is inactive", exception.Message);
        }

        [Fact]
        public async Task ValidateCredentialsAsync_InvalidPassword_ThrowsUnauthorizedException()
        {
            var user = CreateTestUser();
            var password = "WrongPassword123!";
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(user.Email))
                .ReturnsAsync(user);
            _passwordServiceMock.Setup(p => p.VerifyPassword(password, user.Password))
                .Returns(false);

            var exception = await Assert.ThrowsAsync<UnauthorizedException>(
                () => _authService.ValidateCredentialsAsync(user.Email, password)
            );

            Assert.Equal("Invalid email or password", exception.Message);
        }

        [Fact]
        public async Task GetUserByEmailAsync_ExistingUser_ReturnsUser()
        {
            var user = CreateTestUser();
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var result = await _authService.GetUserByEmailAsync(user.Email);

            Assert.NotNull(result);
            Assert.Equal(user.UserId, result.UserId);
            Assert.Equal(user.Email, result.Email);
        }

        [Fact]
        public async Task GetUserByEmailAsync_NonExistingUser_ReturnsNull()
        {
            var email = "nonexistent@example.com";
            _userRepositoryMock.Setup(r => r.GetUserByEmailAsync(email))
                .ReturnsAsync((User?)null);

            var result = await _authService.GetUserByEmailAsync(email);

            Assert.Null(result);
        }
    }
}
