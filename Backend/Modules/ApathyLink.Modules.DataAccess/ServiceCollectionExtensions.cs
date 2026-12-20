using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace ApathyLink.Modules.DataAccess
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataContext(this IServiceCollection services, IConfiguration configuration, string connectionStringName)
        {
            string? connectionString = configuration.GetConnectionString(connectionStringName);
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException($"Connection string `{connectionStringName}` is not configured");
            }

            var connectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);

            connectionStringBuilder.Database = GetSecret(configuration, "db:name");
            connectionStringBuilder.Username = GetSecret(configuration, "db:user");
            connectionStringBuilder.Password = GetSecret(configuration, "db:password");

            services.AddDbContext<DataContext>(options =>
                options.UseNpgsql(connectionStringBuilder.ConnectionString));

            return services;
        }

        private static string GetSecret(IConfiguration configuration, string secret)
        {
            string? value = configuration[secret];
            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidOperationException($"Secret `{secret}` is not configured");
            }

            return value;
        }
    }
}
