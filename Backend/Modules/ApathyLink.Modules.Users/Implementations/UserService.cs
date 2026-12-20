using ApathyLink.Modules.DataAccess;
using ApathyLink.Modules.DataAccess.Models;
using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApathyLink.Modules.Users.Implementations
{
    /// <summary>
    /// Implementation of the contract <see cref="IUserService"/>
    /// </summary>
    internal class UserService : IUserService
    {
        private readonly DataContext _dataContext;

        private PasswordHasher<object> Hasher
             => field ??= new PasswordHasher<object>();

        public UserService(DataContext dataContext) => _dataContext = dataContext;

        /// <inheritdoc/>
        public async Task<IReadOnlyList<UserInfoDTO>> Get()
        {
            return await _dataContext.Users
                .AsNoTracking()
                .Select(u => new UserInfoDTO()
                {
                    ID = u.ID,
                    Name = u.Name,
                    Nickname = u.Nickname
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<UserInfoDTO?> GetByID(int id)
        {
            return await _dataContext.Users
                .AsNoTracking()
                .Where(u => u.ID == id)
                .Select(u => new UserInfoDTO()
                {
                    ID = u.ID,
                    Name = u.Name,
                    Nickname = u.Nickname
                })
                .SingleOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<int> Create(UserCreateDTO userData)
        {
            var hasher = new PasswordHasher<object>();

            var user = new User()
            {
                Name = userData.Name,
                Nickname = userData.Nickname,
                PasswordHash = Hasher.HashPassword(null!, userData.Password)
            };

            _dataContext.Users.Add(user);
            await _dataContext.SaveChangesAsync();

            return user.ID;
        }

        /// <inheritdoc/>
        public async Task<bool> Update(int id, UserUpdateDTO userData)
        {
            User? user = await _dataContext.Users.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            user.Name = userData.Name;
            user.Nickname = userData.Nickname;
            if (!string.IsNullOrEmpty(userData.Password))
            {
                user.PasswordHash = Hasher.HashPassword(null!, userData.Password);
            }
            
            await _dataContext.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> Delete(int id)
        {
            User? user = await _dataContext.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            _dataContext.Users.Remove(user);
            await _dataContext.SaveChangesAsync();

            return true;
        }
    }
}
