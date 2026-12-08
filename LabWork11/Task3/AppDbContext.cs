using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Task3
{

    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=users.db");
        }

        public static void InitializeDatabase()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (!db.Users.Any())
            {
                string keysDir = Path.Combine(AppContext.BaseDirectory, "keys");
                Directory.CreateDirectory(keysDir);

                CreateUserWithKeys(db, "admin", "Admin", Path.Combine(keysDir, "admin.key"));
                CreateUserWithKeys(db, "manager", "Manager", Path.Combine(keysDir, "manager.key"));
                CreateUserWithKeys(db, "user", "User", Path.Combine(keysDir, "user.key"));
                db.SaveChanges();
            }
        }

        private static void CreateUserWithKeys(AppDbContext db, string username, string role, string privateKeyPath)
        {
            using var rsa = RSA.Create(2048);
            byte[] publicKey = rsa.ExportRSAPublicKey();
            byte[] privateKey = rsa.ExportRSAPrivateKey();
            File.WriteAllBytes(privateKeyPath, privateKey);

            db.Users.Add(new User
            {
                Login = username,
                Role = role,
                PublicKey = publicKey
            });
        }
    }
}
