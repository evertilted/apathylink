using ApathyLink.Modules.Users.DTO;

namespace ApathyLink.Modules.Users.Contracts
{
    /// <summary>
    /// The service for managing users
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Get all users
        /// </summary>
        /// <returns>A list of all users</returns>
        Task<IReadOnlyList<UserInfoDTO>> Get();

        /// <summary>
        /// Get a user by their ID
        /// </summary>
        /// <param name="id">User's ID</param>
        /// <returns>The user if exists; null otherwise</returns>
        Task<UserInfoDTO?> GetByID(Guid id);

        /// <summary>
        /// Create a new user
        /// </summary>
        /// <param name="user">New user's data</param>
        /// <returns>New user's ID</returns>
        Task<Guid> Create(UserCreateDTO userData);

        /// <summary>
        /// Update an existing user
        /// </summary>
        /// <param name="id">User's ID</param>
        /// <param name="userData">User's data</param>
        /// <returns>True if any data has been updated; false otherwise</returns>
        Task<bool> Update(Guid id, UserUpdateDTO userData);

        /// <summary>
        /// Delete a user by their ID
        /// </summary>
        /// <param name="id">User's ID</param>
        /// <returns>True if deleted successfully; false otherwise</returns>
        Task<bool> Delete(Guid id);
    }
}
