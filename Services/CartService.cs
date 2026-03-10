using Microsoft.EntityFrameworkCore;
using YoussefWebApp.Data;
using YoussefWebApp.Models;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Services
{
    public class CartService : ICartService
    {
        private readonly StoreContext _context;
        public CartService(StoreContext context) { _context = context; }

        public async Task AddToCartAsync(string userId, int productId, int quantity)
        {
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.AppUserId == userId && c.ProductId == productId);

            if (cartItem == null)
            {
                _context.CartItems.Add(new CartItem { ProductId = productId, Quantity = quantity, AppUserId = userId });
            }
            else
            {
                cartItem.Quantity += quantity;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<object>> GetUserCartAsync(string userId)
        {
            return await _context.CartItems
                .Where(c => c.AppUserId == userId)
                .Include(c => c.Product)
                .Select(c => new {
                    c.Id,
                    c.ProductId,
                    ProductName = c.Product!.Name,
                    Price = c.Product.Price,
                    c.Quantity,
                    TotalPrice = c.Quantity * c.Product.Price,
                    ImageUrl = c.Product.ImageUrl
                }).ToListAsync();
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var item = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == cartItemId && c.AppUserId == userId);
            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            var items = await _context.CartItems.Where(c => c.AppUserId == userId).ToListAsync();
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}
