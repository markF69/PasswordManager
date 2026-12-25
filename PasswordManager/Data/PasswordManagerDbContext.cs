using Microsoft.EntityFrameworkCore;
using PasswordManager.Model;

namespace PasswordManager.Data
{
    internal class PasswordManagerDbContext : DbContext
    {
        public DbSet<User> UsersTable { get; set; }
        public DbSet<Entry> EntiresTable { get; set; }
        public DbSet<Category> CategoriesTable { get; set; }

        public string DbPath { get; }

        //public PasswordManagerDbContext()
        //{
        //    var folder = Environment.SpecialFolder.MyDocuments;
        //    var path = Environment.GetFolderPath(folder);
        //    DbPath = System.IO.Path.Join(path, "PasswordManager.db");
        //}

        public PasswordManagerDbContext(DbContextOptions<PasswordManagerDbContext> options)
            : base(options)
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlite($"Data Source={DbPath}");
        //}

    }
}
