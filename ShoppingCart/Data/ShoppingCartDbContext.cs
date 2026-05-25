using Microsoft.EntityFrameworkCore;
using ShoppingCart.Models;

namespace ShoppingCart.Data;

public class ShoppingCartDbContext : DbContext
{
    public ShoppingCartDbContext(DbContextOptions<ShoppingCartDbContext> options) : base(options) { }
    public DbSet<User> Users { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Stock> Stock { get; set; }
    public DbSet<CartEntry> CartEntries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Stock>()
            .HasOne(s => s.Product)
            .WithOne()
            .HasForeignKey<Stock>(s => s.ProductId);

        modelBuilder.Entity<CartEntry>()
            .HasOne(e => e.User)
            .WithMany()
            .HasForeignKey(e => e.UserId);

        modelBuilder.Entity<CartEntry>()
            .HasOne(e => e.Product)
            .WithMany()
            .HasForeignKey(e => e.ProductId);

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "Alice" },
            new User { Id = 2, Name = "Bob" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Price = 999.99m },
            new Product { Id = 2, Name = "Mouse", Price = 29.99m },
            new Product { Id = 3, Name = "Keyboard", Price = 49.99m }
        );

        modelBuilder.Entity<Stock>().HasData(
            new Stock { Id = 1, ProductId = 1, AvailableQuantity = 10 },
            new Stock { Id = 2, ProductId = 2, AvailableQuantity = 50 },
            new Stock { Id = 3, ProductId = 3, AvailableQuantity = 30 }
        );
    }
}
