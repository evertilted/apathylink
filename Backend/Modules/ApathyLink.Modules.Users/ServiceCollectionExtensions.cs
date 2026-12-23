using ApathyLink.Modules.Users.Contracts;
using ApathyLink.Modules.Users.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace ApathyLink.Modules.Users
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddModuleUsers(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPasswordHasherService, PasswordHasherService>();
            return services;
        }
    }
}
