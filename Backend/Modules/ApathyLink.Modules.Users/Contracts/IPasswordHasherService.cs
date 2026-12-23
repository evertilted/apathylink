namespace ApathyLink.Modules.Users.Contracts
{
    /// <summary>
    /// The service for managing password hashing
    /// </summary>
    public interface IPasswordHasherService
    {
        /// <summary>
        /// Hash the password
        /// </summary>
        /// <param name="password">The password</param>
        /// <returns>The hash</returns>
        string Hash(string password);

        /// <summary>
        /// Check if a password matches a hash
        /// </summary>
        /// <param name="password">The password</param>
        /// <param name="hash">The hash</param>
        /// <returns>True if password matches hash; false otherwise</returns>
        bool Verify(string password, string hash);
    }
}
