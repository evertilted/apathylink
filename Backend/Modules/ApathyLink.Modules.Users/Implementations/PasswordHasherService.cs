using ApathyLink.Modules.Users.Contracts;
using Microsoft.AspNetCore.Identity;

namespace ApathyLink.Modules.Users.Implementations
{
    /// <summary>
    /// The service for managing password hashing
    /// </summary>
    internal class PasswordHasherService : IPasswordHasherService
    {
        private PasswordHasher<object> Hasher
            => field ??= new PasswordHasher<object>();

        public PasswordHasherService() { }

        /// <summary>
        /// Hash the password
        /// </summary>
        /// <param name="user">The user</param>
        /// <param name="password">The password</param>
        /// <returns>The hash</returns>
        public string Hash(string password)
        {
            return Hasher.HashPassword(null!, password);
        }

        /// <summary>
        /// Check if a password matches a hash
        /// </summary>
        /// <param name="password">The password</param>
        /// <param name="hash">The hash</param>
        /// <returns>True if password matches hash; false otherwise</returns>
        public bool Verify(string password, string hash)
        {
            PasswordVerificationResult result = Hasher.VerifyHashedPassword(null!, password, hash);
            return 
                result == PasswordVerificationResult.Success ||
                result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
