using ApathyLink.Middleware;
using ApathyLink.Modules.DataAccess;
using ApathyLink.Modules.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace ApathyLink
{
    public class Server
    {
        public static void Main(string[] args)
        {
            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add services to the container.

                builder.Services.AddControllers();
                
                // custom extensions
                builder.Services.AddDataContext(builder.Configuration, "Base");
                builder.Services.AddModuleUsers();

                // authentication
                builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                     .AddJwtBearer(options =>
                     {
                         options.Authority = "http://localhost:8080/realms/apathy-web";
                         options.Audience = "apathy-client";
                         options.MapInboundClaims = false;
                         options.RequireHttpsMetadata = false;
                     });

                var app = builder.Build();

                // Configure the HTTP request pipeline.

                app.UseHttpsRedirection();

                app.UseAuthentication();
                app.UseAuthorization();

                app.UseMiddleware<UserProvisioningMiddleware>();

                app.MapControllers();

                app.Run();
            }
            catch 
            {
                throw; // todo. i'm gonna do some crash log generation here probably.
            }
        }
    }
}
