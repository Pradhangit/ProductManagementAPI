using Microsoft.EntityFrameworkCore;
using ProductManagement.Models;

namespace ProductManagement.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }


        public DbSet<User5362> Users { get; set; }

        public DbSet<Product5362> Products { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User5362>()
                .ToTable("User5362")
                .HasKey(x => x.UserId);



            modelBuilder.Entity<Product5362>()
                .ToTable("Product5362")
                .HasKey(x => x.ProductId);



            base.OnModelCreating(modelBuilder);
        }

    }
}