using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.Enum;
using PhotoBooths.Models;
using PhotoBooths.Repository;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Tests.Repository
{
    public class UserRepositoryTests : IDisposable
    {
        private readonly RepositoryDbContext _context;
        private readonly AutoMapperConfig _mapperConfig;
        private readonly UserRepository _repository;

        public UserRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<RepositoryDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RepositoryDbContext(options);
            _mapperConfig = new AutoMapperConfig();
            _repository = new UserRepository(_context, _mapperConfig);

            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var user = new User
            {
                UserId = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Password = "hashedpassword",
                PhoneNumber = "1234567890",
                Address = "123 Test St",
                Roles = [RoleName.CUSTOMER],
                IsActive = true
            };

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        [Fact]
        public void GetUsers_ReturnsAllUsers()
        {
            var users = _repository.GetUsers();

            Assert.Single(users);
            Assert.Equal("john@example.com", users.First().Email);
        }

        [Fact]
        public void GetUserById_ExistingUser_ReturnsUser()
        {
            var user = _repository.GetUserById(1);

            Assert.NotNull(user);
            Assert.Equal(1, user.UserId);
            Assert.Equal("John", user.FirstName);
        }

        [Fact]
        public void GetUserById_NonExistingUser_ReturnsNull()
        {
            var user = _repository.GetUserById(999);

            Assert.Null(user);
        }

        [Fact]
        public void InsertUser_ValidUser_InsertsUser()
        {
            var userDto = new UserDto(
                0,
                "Jane",
                "Smith",
                "jane@example.com",
                "hashedpassword",
                "0987654321",
                "456 Test Ave",
                new List<string> { "CUSTOMER" }
            );

            _repository.InsertUser(userDto);
            _repository.Save();

            var users = _repository.GetUsers();
            Assert.Equal(2, users.Count());
        }

        [Fact]
        public void DeleteUserById_ExistingUser_DeletesUser()
        {
            _repository.DeleteUserById(1);
            _repository.Save();

            var users = _repository.GetUsers();
            Assert.Empty(users);
        }

        [Fact]
        public void DeleteUserById_NonExistingUser_DoesNotThrow()
        {
            var exception = Record.Exception(() =>
            {
                _repository.DeleteUserById(999);
                _repository.Save();
            });

            Assert.Null(exception);
        }

        [Fact]
        public async Task GetUserByEmailAsync_ExistingEmail_ReturnsUser()
        {
            var user = await _repository.GetUserByEmailAsync("john@example.com");

            Assert.NotNull(user);
            Assert.Equal("john@example.com", user.Email);
            Assert.Equal("John", user.FirstName);
        }

        [Fact]
        public async Task GetUserByEmailAsync_NonExistingEmail_ReturnsNull()
        {
            var user = await _repository.GetUserByEmailAsync("nonexistent@example.com");

            Assert.Null(user);
        }

        public void Dispose()
        {
            _repository.Dispose();
            _context.Dispose();
        }
    }
}
