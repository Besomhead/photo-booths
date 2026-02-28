using PhotoBooths.DTO;
using PhotoBooths.Models;

namespace PhotoBooths.Interfaces
{
    public interface IAuthService
    {
        Task<User> CreateUserAsync(UserDto userDto, string password);
        Task<User?> ValidateCredentialsAsync(string email, string password);
        Task<User?> GetUserByEmailAsync(string email);
    }
}