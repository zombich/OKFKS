using Microsoft.EntityFrameworkCore;

namespace LabWork13.Context
{

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=users_sha256.db");
    }
}
