using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Task2
{
    public class AppDbContext : DbContext
    {

        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=users.db");
        }

        public static void CreateDb()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Users.Any())
            {
                db.Users.AddRange(
                    new User { Login = "admin", Password = "123", Role = "Admin" },
                    new User { Login = "manager", Password = "123", Role = "Manager" },
                    new User { Login = "user", Password = "123", Role = "User" },
                    new User { Login = "polzovatel", Password = "123", Role = "User" },
                    new User { Login = "asdqwerty", Password = "123", Role = "User" },
                    new User { Login = "qwertyu", Password = "123", Role = "User" },
                    new User { Login = "zxvvc", Password = "123", Role = "User" },
                    new User { Login = "hghdf", Password = "123", Role = "User" },
                    new User { Login = "qasddf", Password = "123", Role = "User" }
                );
                db.SaveChanges();
            }
        }
    }
}
