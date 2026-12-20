using ApathyLink.Modules.DataAccess;
using ApathyLink.Modules.Users;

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

                var app = builder.Build();

                // Configure the HTTP request pipeline.

                app.UseHttpsRedirection();

                app.UseAuthorization();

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
