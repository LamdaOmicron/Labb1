using Lab1OPP.Data;
using Lab1OPP.Models;
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

class Program
{
    static void Main()
    {
        using (var db = new AppDbContext())
        {
            db.Database.Migrate();
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== SHOP MANAGEMENT SYSTEM =====");
            Console.WriteLine("1) Show Products");
            Console.WriteLine("2) Add Product");
            Console.WriteLine("3) Edit Product");
            Console.WriteLine("4) Delete Product");
            Console.WriteLine("5) Show Users");
            Console.WriteLine("6) Create Order");
            Console.WriteLine("7) Show Orders (with items)");
            Console.WriteLine("0) Exit");
            Console.Write("\nSelect option: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ShowProducts(); Pause(); break;
                case "2": AddProduct(); Pause(); break;
                case "3": EditProduct(); Pause(); break;
                case "4": DeleteProduct(); Pause(); break;
                case "5": ShowUsers(); Pause(); break;
                case "6": CreateOrder(); Pause(); break;
                case "7": ShowOrders(); Pause(); break;
                case "0": return;
                default:
                    Console.WriteLine("Invalid option.");
                    Pause();
                    break;
            }
        }
    }

    // ---------------- PRODUCTS ----------------

    static void ShowProducts()
    {
        using var db = new AppDbContext();
        var products = db.Products.OrderBy(p => p.Id).ToList();

        Console.WriteLine("\n--- Products ---");

        if (!products.Any())
        {
            Console.WriteLine("No products found.");
            return;
        }

        foreach (var p in products)
        {
            Console.WriteLine($"{p.Id}: {p.Name} | Price: {p.Price} | Stock: {p.Quantity} | Category: {p.Category}");
            if (!string.IsNullOrWhiteSpace(p.Description))
                Console.WriteLine($"   Description: {p.Description}");
        }
    }

    static void AddProduct()
    {
        using var db = new AppDbContext();

        Console.WriteLine("\n--- Add Product ---");

        var name = ReadRequired("Name: ");
        var description = ReadOptional("Description: ");
        var price = ReadDecimal("Price: ");
        var quantity = ReadInt("Quantity: ", 0);
        var category = ReadOptional("Category: ");

        db.Products.Add(new Product
        {
            Name = name,
            Description = description,
            Price = price,
            Quantity = quantity,
            Category = category
        });

        db.SaveChanges();
        Console.WriteLine("Product added successfully.");
    }

    static void EditProduct()
    {
        using var db = new AppDbContext();

        Console.WriteLine("\n--- Edit Product ---");
        var id = ReadInt("Product ID: ", 1);

        var product = db.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.WriteLine($"Current: {product.Name} | {product.Price} | {product.Quantity} | {product.Category}");

        var name = ReadOptional("New Name (Enter to skip): ");
        var description = ReadOptional("New Description (Enter to skip): ");
        var priceInput = ReadOptional("New Price (Enter to skip): ");
        var quantityInput = ReadOptional("New Quantity (Enter to skip): ");
        var category = ReadOptional("New Category (Enter to skip): ");

        if (!string.IsNullOrWhiteSpace(name)) product.Name = name;
        if (!string.IsNullOrWhiteSpace(description)) product.Description = description;
        if (!string.IsNullOrWhiteSpace(category)) product.Category = category;
        if (decimal.TryParse(priceInput, out var newPrice))
            product.Price = newPrice;

        if (int.TryParse(quantityInput, out var newQuantity) && newQuantity >= 0)
            product.Quantity = newQuantity;

        db.SaveChanges();
        Console.WriteLine("Product updated successfully.");
    }

    static void DeleteProduct()
    {
        using var db = new AppDbContext();

        Console.WriteLine("\n--- Delete Product ---");
        var id = ReadInt("Product ID: ", 1);

        var product = db.Products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        db.Products.Remove(product);

        try
        {
            db.SaveChanges();
            Console.WriteLine("Product deleted.");
        }
        catch
        {
            Console.WriteLine("Cannot delete product because it is used in orders.");
        }
    }

    // ---------------- USERS ----------------

    static void ShowUsers()
    {
        using var db = new AppDbContext();
        var users = db.Users.OrderBy(u => u.Id).ToList();

        Console.WriteLine("\n--- Users ---");

        if (!users.Any())
        {
            Console.WriteLine("No users found.");
            return;
        }

        foreach (var u in users)
            Console.WriteLine($"{u.Id}: {u.Name} | {u.Email}");
    }

    // ---------------- ORDERS ----------------

    static void CreateOrder()
    {
        using var db = new AppDbContext();

        Console.WriteLine("\n--- Create Order ---");

        var users = db.Users.ToList();

        if (!users.Any())
        {
            Console.WriteLine("No users available.");
            return;
        }

        Console.WriteLine("Users:");
        foreach (var u in users)
            Console.WriteLine($"{u.Id}: {u.Name}");

        var userId = ReadInt("User ID: ", 1);

        if (!db.Users.Any(u => u.Id == userId))
        {
            Console.WriteLine("User not found.");
            return;
        }

        var address = ReadRequired("Delivery Address: ");

        var order = new Order
        {
            UserId = userId,
            Date = DateTime.Now,
            Status = "New",
            DeliveryAddress = address,
            Quantity = 0
        };

        db.Orders.Add(order);
        db.SaveChanges();

        int totalQuantity = 0;

        while (true)
        {
            Console.WriteLine("\nAvailable products:");
            foreach (var p in db.Products)
                Console.WriteLine($"{p.Id}: {p.Name} (Stock: {p.Quantity})");

            var productId = ReadInt("Product ID (0 to finish): ", 0);
            if (productId == 0) break;

            var product = db.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                continue;
            }

            var quantity = ReadInt("Quantity: ", 1);

            if (quantity > product.Quantity)
            {
                Console.WriteLine("Not enough stock.");
                continue;
            }

            product.Quantity -= quantity;

            db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = productId,
                Quantity = quantity
            });

            totalQuantity += quantity;
            db.SaveChanges();
        }

        order.Quantity = totalQuantity;
        db.SaveChanges();

        Console.WriteLine($"Order #{order.Id} created successfully.");
    }

    static void ShowOrders()
    {
        using var db = new AppDbContext();

        var orders = db.Orders
            .Include(o => o.User)
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .ToList();

        Console.WriteLine("\n--- Orders ---");

        if (!orders.Any())
        {
            Console.WriteLine("No orders found.");
            return;
        }
        foreach (var o in orders)
        {
            Console.WriteLine($"\nOrder #{o.Id}");
            Console.WriteLine($"Date: {o.Date}");
            Console.WriteLine($"Status: {o.Status}");
            Console.WriteLine($"User: {o.User?.Name}");
            Console.WriteLine($"Address: {o.DeliveryAddress}");

            foreach (var item in o.Items)
            {
                Console.WriteLine($" - {item.Product?.Name} x{item.Quantity}");
            }
        }
    }

    // ---------------- HELPERS ----------------

    static string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            Console.WriteLine("This field is required.");
        }
    }

    static string ReadOptional(string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? "";
    }

    static int ReadInt(string message, int min)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= min)
                return value;

            Console.WriteLine($"Enter an integer >= {min}.");
        }
    }

    static decimal ReadDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out var value) && value >= 0)
                return value;

            Console.WriteLine("Enter a valid decimal number.");
        }
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}