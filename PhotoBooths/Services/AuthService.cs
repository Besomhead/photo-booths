using PhotoBooths.DTO;
using PhotoBooths.Exceptions;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly AutoMapperConfig _mapperConfig;

        public AuthService(IUserRepository userRepository, IPasswordService passwordService, AutoMapperConfig mapperConfig)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _mapperConfig = mapperConfig;
        }

        public async Task<User> CreateUserAsync(UserDto userDto, string password)
        {
            var mapper = _mapperConfig.GetMapper();
            var user = mapper.Map<User>(userDto);
            user.Password = _passwordService.HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
            user.IsActive = true;

            _userRepository.InsertUser(mapper.Map<UserDto>(user));
            _userRepository.Save();

            return await Task.FromResult(user);
        }

        public async Task<User?> ValidateCredentialsAsync(string email, string password)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                throw new UnauthorizedException("Invalid email or password");
            }

            if (!user.IsActive)
            {
                throw new ForbiddenException("User account is inactive");
            }

            if (!_passwordService.VerifyPassword(password, user.Password))
            {
                throw new UnauthorizedException("Invalid email or password");
            }

            return user;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }
    }
}