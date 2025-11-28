using StoreInventory.Api.Models;

namespace StoreInventory.Api.Data
{
    public static class DbInitializer
    {
        public static void Seed(StoreContext context)
        {
            if (context.Categories.Any()) return; // Already seeded

            // Seed categories
            var categories = new Category[]
            {
                new Category { Name = "Electronics" },
                new Category { Name = "Clothing" },
                new Category { Name = "Home & Kitchen" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // Seed products
            var products = new Product[]
            {
                new Product { Name = "Laptop", Description = "Gaming Laptop", Price = 1500, CategoryId = categories[0].Id },
                new Product { Name = "Smartphone", Description = "Android Phone", Price = 800, CategoryId = categories[0].Id },
                new Product { Name = "T-Shirt", Description = "Cotton T-Shirt", Price = 25, CategoryId = categories[1].Id },
                new Product { Name = "Coffee Maker", Description = "Automatic Coffee Machine", Price = 120, CategoryId = categories[2].Id }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // Seed inventories
            var inventories = products.Select(p => new Inventory
            {
                ProductId = p.Id,
                Stock = 50
            }).ToArray();
            context.Inventories.AddRange(inventories);
            context.SaveChanges();
        }
    }
}
