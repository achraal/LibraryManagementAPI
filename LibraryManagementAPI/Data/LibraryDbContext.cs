using LibraryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;


namespace LibraryManagementAPI.Data
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseInMemoryDatabase("LibraryDB");
    }

}
