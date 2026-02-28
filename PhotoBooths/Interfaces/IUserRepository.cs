using PhotoBooths.DTO;
using PhotoBooths.Models;

namespace PhotoBooths.Interfaces
{
    public interface IUserRepository : IDisposable
    {
        IEnumerable<UserDto> GetUsers();
        UserDto? GetUserById(int userId);
        void InsertUser(UserDto user);
        void DeleteUserById(int userId);
        void UpdateUser(UserDto user);

        Task<User?> GetUserByEmailAsync(string email);

        void Save();
    }
}
