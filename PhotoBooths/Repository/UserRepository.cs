using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PhotoBooths.DTO;
using PhotoBooths.Interfaces;
using PhotoBooths.Models;
using PhotoBooths.Repository.Configuration;

namespace PhotoBooths.Repository
{
    public class UserRepository : IUserRepository, IDisposable
    {
        private RepositoryDbContext Context;
        private Mapper Mapper;

        public UserRepository(RepositoryDbContext context, AutoMapperConfig mapperConfig)
        {
            Context = context;
            Mapper = mapperConfig.GetMapper();
        }

        public IEnumerable<UserDto> GetUsers()
        {
            return [.. Context.Users.Select(Mapper.Map<UserDto>)];
        }

        public UserDto? GetUserById(int id)
        {
            var user = Context.Users.Find(id);
            return user != null ? Mapper.Map<UserDto>(user) : null;
        }

        public void InsertUser(UserDto user)
        {
            Context.Users.Add(Mapper.Map<User>(user));
        }

        public void DeleteUserById(int id)
        {
            User? user = Context.Users.Find(id);
            if (user != null)
            {
                Context.Users.Remove(user);
            }
        }

        public void UpdateUser(UserDto user)
        {
            Context.Entry(user).State = EntityState.Modified;
        }

        public void Save()
        {
            Context.SaveChanges();
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await Context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    Context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
