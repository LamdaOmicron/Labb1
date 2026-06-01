using Lab1OPP.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Lab1OPP.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderItem> OrderItems { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=shop.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Optional constraints / mapping ---
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            // --- Relationships ---
            // User (1) -> (M) Orders
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order (1) -> (M) OrderItems
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product (1) -> (M) OrderItems
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- Seed data ---
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Name = "Ksenia", Email = "ksenia@mail.com", Password = "12345" },
                new User { Id = 2, Name = "Ivan", Email = "ivan@mail.com", Password = "qwerty" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Headphones",
                    Description = "Wireless Bluetooth headphones",
                    Price = 2999.90m,
                    Quantity = 15,
                    Category = "Electronics"
                },
                new Product
                {
                    Id = 2,
                    Name = "Keyboard",
                    Description = "Mechanical keyboard",
                    Price = 4590.00m,
                    Quantity = 8,
                    Category = "Electronics"
                },
                new Product
                {
                    Id = 3,
                    Name = "Mug",
                    Description = "Ceramic mug 350 ml",
                    Price = 390.00m,
                    Quantity = 40,
                    Category = "Kitchenware"
                }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order
                {
                    Id = 1,
                    UserId = 1,
                    Date = new DateTime(2026, 01, 10),
                    Status = "New",
                    Quantity = 3,
                    DeliveryAddress = "10 Moskovskaya St, Novocherkassk"
                },
                new Order
                {
                    Id = 2,
                    UserId = 2,
                    Date = new DateTime(2026, 02, 05),
                    Status = "Delivered",
                    Quantity = 1,
                    DeliveryAddress = "25 Budyonnovskiy Ave, Rostov-on-Don"
                }
            );

            modelBuilder.Entity<OrderItem>().HasData(
                new OrderItem { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1 },
                new OrderItem { Id = 2, OrderId = 1, ProductId = 2, Quantity = 1 },
                new OrderItem { Id = 3, OrderId = 1, ProductId = 3, Quantity = 1 },
                new OrderItem { Id = 4, OrderId = 2, ProductId = 3, Quantity = 1 }
            );
        }
    }
}