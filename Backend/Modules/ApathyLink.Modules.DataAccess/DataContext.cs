using Microsoft.EntityFrameworkCore;
using ApathyLink.Modules.DataAccess.Models;
using ApathyLink.Modules.DataAccess.Configurations;

namespace ApathyLink.Modules.DataAccess
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}
