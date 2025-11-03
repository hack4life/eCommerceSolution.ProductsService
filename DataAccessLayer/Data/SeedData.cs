using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Data
{
    public class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists to avoid duplicates
            if (await context.Products.AnyAsync())
                return;

            // Add initial seed data
            var products = new List<Product>
            {
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Oak Dining Table",
                    Category = "Dining Room",
                    UnitPrice = 899.99m,
                    QuantityInStock = 15
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Leather Recliner Sofa",
                    Category = "Living Room",
                    UnitPrice = 1299.50m,
                    QuantityInStock = 10
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Queen Bed Frame with Headboard",
                    Category = "Bedroom",
                    UnitPrice = 749.00m,
                    QuantityInStock = 20
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Glass Coffee Table",
                    Category = "Living Room",
                    UnitPrice = 299.00m,
                    QuantityInStock = 25
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Modern Bookshelf",
                    Category = "Office",
                    UnitPrice = 199.99m,
                    QuantityInStock = 40
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Ergonomic Office Chair",
                    Category = "Office",
                    UnitPrice = 249.50m,
                    QuantityInStock = 35
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Marble Top Side Table",
                    Category = "Living Room",
                    UnitPrice = 159.00m,
                    QuantityInStock = 30
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Solid Wood Wardrobe",
                    Category = "Bedroom",
                    UnitPrice = 999.00m,
                    QuantityInStock = 12
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Velvet Accent Chair",
                    Category = "Living Room",
                    UnitPrice = 349.99m,
                    QuantityInStock = 18
                },
                new Product
                {
                    ProductID = Guid.NewGuid(),
                    ProductName = "Rustic Nightstand",
                    Category = "Bedroom",
                    UnitPrice = 129.99m,
                    QuantityInStock = 40
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
