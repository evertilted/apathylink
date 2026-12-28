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

        public UserService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        /// <inheritdoc/>
        public async Task<IReadOnlyList<UserInfoDTO>> Get()
        {
            return await _dataContext.Users
                .AsNoTracking()
                .Select(u => new UserInfoDTO()
                {
                    Id = u.Id,
                    Login = u.Login,
                    Nickname = u.Nickname
                })
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<UserInfoDTO?> GetById(Guid id)
        {
            return await _dataContext.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserInfoDTO()
                {
                    Id = u.Id,
                    Login = u.Login,
                    Nickname = u.Nickname
                })
                .SingleOrDefaultAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> IsKeycloakIdRegistered(Guid keycloakId)
        {
            return await _dataContext.Users
                .AsNoTracking()
                .AnyAsync(u => u.KeycloakId == keycloakId);
        }

        /// <inheritdoc/>
        public async Task<Guid> Create(UserCreateDTO userData)
        {
            var user = new User()
            {
                KeycloakId = userData.KeycloakId,
                Login = userData.Login,
                Nickname = userData.Nickname
            };

            try
            {
                _dataContext.Users.Add(user);
                await _dataContext.SaveChangesAsync();
                return user.Id;
            }
            catch (DbUpdateException e) when (e.InnerException is Npgsql.PostgresException { SqlState: "23505" })
            {
                _dataContext.Entry(user).State = EntityState.Detached;
                return user.Id;
            }
        }

        /// <inheritdoc/>
        public async Task<bool> Update(Guid id, UserUpdateDTO userData)
        {
            User? user = await _dataContext.Users.FindAsync(id);

            if (user == null)
            {
                return false;
            }

            user.Nickname = userData.Nickname;
            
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

            try
            {
                _dataContext.Users.Remove(user);
                await _dataContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                _dataContext.Entry(user).State = EntityState.Detached;
                return false;
            }
        }
    }
}
