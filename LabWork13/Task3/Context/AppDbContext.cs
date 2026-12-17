using Microsoft.EntityFrameworkCore;

namespace Lab13.Context
{

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=users_password_hasher.db");
    }
}
