using ApathyLink.Modules.DataAccess;
using ApathyLink.Modules.DataAccess.Models;
using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.DTO;
using Microsoft.EntityFrameworkCore;

namespace ApathyLink.Modules.Users.Implementations
{
    /// <summary>
    /// The service for managing users
    /// </summary>
    internal class UserService : IUserService
    {
        private readonly DataContext _dataContext;
        private readonly IPasswordHasherService _hasher;

        public UserService(DataContext dataContext, IPasswordHasherService hasher)
        {
            _dataContext = dataContext;
            _hasher = hasher;
        }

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
        public async Task<UserInfoDTO?> GetByID(Guid id)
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
        public async Task<Guid> Create(UserCreateDTO userData)
        {
            var user = new User()
            {
                Name = userData.Name,
                Nickname = userData.Nickname,
                PasswordHash = _hasher.Hash(userData.Password)
            };

            _dataContext.Users.Add(user);
            await _dataContext.SaveChangesAsync();

            return user.ID;
        }

        /// <inheritdoc/>
        public async Task<bool> Update(Guid id, UserUpdateDTO userData)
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
                user.PasswordHash = _hasher.Hash(userData.Password);
            }
            
            await _dataContext.SaveChangesAsync();

            return true;
        }

        /// <inheritdoc/>
        public async Task<bool> Delete(Guid id)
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
