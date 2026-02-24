using Example.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Example.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users => Set<Users>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderedItem> OrderedItems => Set<OrderedItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>().ToTable("Users");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<OrderedItem>().ToTable("OrderedItems");

            modelBuilder.Entity<Order>(e =>
            {
                e.HasOne(o => o.User)
                 .WithMany(u => u.Orders)
                 .HasForeignKey(o => o.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OrderedItem>(e =>
            {
                e.HasKey(oi => new { oi.OrderId, oi.ProductCode });

                e.HasOne(oi => oi.Order)
                 .WithMany(o => o.Items)
                 .HasForeignKey(oi => oi.OrderId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(oi => oi.Product)
                 .WithMany(p => p.OrderedItems)
                 .HasForeignKey(oi => oi.ProductCode)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderedItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);


            //modelBuilder.Entity<Users>().HasData(
            //    new Users { UserId = 8, Name = "Mehmet" },
            //    new Users { UserId = 9, Name = "Cemal" },
            //    new Users { UserId = 10, Name = "Suay" }
            //);

            //modelBuilder.Entity<Product>().HasData(
            //    new Product { ProductCode = 1001, ProductName = "Pizza", Price = 9.99m },
            //    new Product { ProductCode = 2002, ProductName = "Burger", Price = 5.99m },
            //    new Product { ProductCode = 3003, ProductName = "Pasta", Price = 7.49m }
            //);

            //modelBuilder.Entity<Order>().HasData(
            //    new Order { OrderId = 1, UserId = 8, OrderDate = new DateTime(2025, 8, 13) },
            //    new Order { OrderId = 2, UserId = 9, OrderDate = new DateTime(2025, 8, 14) },
            //    new Order { OrderId = 3, UserId = 10, OrderDate = new DateTime(2025, 8, 15) }
            //);

            //modelBuilder.Entity<OrderedItem>().HasData(
            //    new OrderedItem { OrderId = 1, ProductCode = 1001, Quantity = 1, UnitPrice = 9.99m },
            //    new OrderedItem { OrderId = 1, ProductCode = 2002, Quantity = 2, UnitPrice = 5.99m },
            //    new OrderedItem { OrderId = 2, ProductCode = 3003, Quantity = 1, UnitPrice = 7.49m },
            //    new OrderedItem { OrderId = 3, ProductCode = 1001, Quantity = 3, UnitPrice = 9.99m }
            //);
        }
    }
}
