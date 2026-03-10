using Microsoft.EntityFrameworkCore;
using YoussefWebApp.Models;

namespace YoussefWebApp.Data
{
    public class StoreContextSeed
    {
        public static async Task SeedAsync(StoreContext context)
        {
            // 1. إضافة الأقسام أولاً لو مش موجودة
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Shoes" },
                    new Category { Name = "Clothes" },
                    new Category { Name = "Accessories" }
                };

                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // 2. إضافة المنتجات وربطها بالأقسام
            if (!await context.Products.AnyAsync())
            {
                var shoesCat = await context.Categories.FirstAsync(c => c.Name == "Shoes");
                var clothesCat = await context.Categories.FirstAsync(c => c.Name == "Clothes");
                var accCat = await context.Categories.FirstAsync(c => c.Name == "Accessories");

                var products = new List<Product>
                {
                    new Product { Name = "Adidas Shoes", Price = 1200, Sku = "AD-200", CategoryId = shoesCat.Id, ImageUrl = "/images/shoes1.jpg" },
                    new Product { Name = "Nike T-Shirt", Price = 800, Sku = "NK-100", CategoryId = clothesCat.Id, ImageUrl = "/images/shirt1.jpg" },
                    new Product { Name = "Puma Backpack", Price = 1500, Sku = "PM-300", CategoryId = accCat.Id, ImageUrl = "/images/bag1.jpg" },
                    new Product { Name = "Running Sneakers", Price = 2000, Sku = "RS-400", CategoryId = shoesCat.Id, ImageUrl = "/images/shoes2.jpg" }
                };

                context.Products.AddRange(products);
                await context.SaveChangesAsync();
            }
        }
    }
}