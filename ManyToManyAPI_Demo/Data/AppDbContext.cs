using Microsoft.EntityFrameworkCore;
using ManyToManyAPI_Demo.Models;

namespace ManyToManyAPI_Demo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<BookOrder> BookOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BookOrder>()
                .HasKey(bo => new { bo.BookId, bo.OrderId });

            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Book)
                .WithMany(b => b.Orders)
                .HasForeignKey(bo => bo.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookOrder>()
                .HasOne(bo => bo.Order)
                .WithMany(o => o.Books)
                .HasForeignKey(bo => bo.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}