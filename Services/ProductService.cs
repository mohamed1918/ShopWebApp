using Microsoft.EntityFrameworkCore;
using YoussefWebApp.Data;
using YoussefWebApp.DTOs;
using YoussefWebApp.Models;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Services
{
    public class ProductService : IProductService
    {
        private readonly StoreContext _context;

        public ProductService(StoreContext context)
        {
            _context = context;
        }

        // النسخة الصحيحة والوحيدة للعرض
        public async Task<object> GetProductsAsync(string? category, string? search, string? sort, int pageNumber, int pageSize)
        {
            var query = _context.Products.Include(p => p.Category).AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category.Name == category);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(p => p.Name.Contains(search));

            var totalItems = await query.CountAsync();

            query = sort switch
            {
                "priceAsc" => query.OrderBy(p => p.Price),
                "priceDesc" => query.OrderByDescending(p => p.Price),
                _ => query.OrderBy(p => p.Name)
            };

            var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .Select(p => new ProductResponseDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Sku = p.Sku,
                    ImageUrl = p.ImageUrl,
                    Category = p.Category.Name
                }).ToListAsync();

            return new { TotalItems = totalItems, TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize), CurrentPage = pageNumber, Items = items };
        }

        // ميثود الإضافة مع ربط القسم (Category)
        public async Task<int> CreateProductAsync(ProductResponseDto productDto, IFormFile imageFile)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == productDto.Category);
            if (category == null) throw new Exception("Category not found");

            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                Sku = productDto.Sku,
                CategoryId = category.Id
            };

            if (imageFile != null && imageFile.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
                product.ImageUrl = "/images/" + fileName;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        public async Task<ProductResponseDto?> GetProductBySkuAsync(string sku)
        {
            var product = await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Sku == sku);
            if (product == null) return null;

            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Sku = product.Sku,
                ImageUrl = product.ImageUrl,
                Category = product.Category.Name
            };
        }

        public async Task UpdateProductAsync(int id, ProductResponseDto productDto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                var category = await _context.Categories.FirstOrDefaultAsync(c => c.Name == productDto.Category);
                product.Name = productDto.Name;
                product.Price = productDto.Price;
                if (category != null) product.CategoryId = category.Id;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}