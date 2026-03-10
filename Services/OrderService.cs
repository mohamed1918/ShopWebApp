using Microsoft.EntityFrameworkCore;
using YoussefWebApp.Data;
using YoussefWebApp.Models;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly StoreContext _context;
        private readonly IEmailService _emailService;

        public OrderService(StoreContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<int> CreateOrderAsync(string userId, string city, string street, string phone)
        {
            // 1. Get Cart Items (No need for try-catch, Middleware handles DB errors)
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.AppUserId == userId)
                .ToListAsync();

            if (!cartItems.Any()) return 0;

            // 2. Prepare Order Object
            var order = new Order
            {
                AppUserId = userId,
                City = city,
                StreetAddress = street,
                PhoneNumber = phone,
                OrderDate = DateTime.Now,
                TotalPrice = cartItems.Sum(i => i.Quantity * i.Product!.Price),
                OrderItems = cartItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Price = i.Product!.Price,
                    Quantity = i.Quantity
                }).ToList()
            };

            // 3. Database Operations
            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            // 4. Background Tasks: Send Confirmation Email
            // We keep try-catch here so an email failure doesn't rollback the order
            _ = Task.Run(async () =>
            {
                try
                {
                    var user = await _context.Users.FindAsync(userId);
                    if (user?.Email != null)
                    {
                        var subject = $"Order Confirmation #{order.Id}";
                        var body = $@"
                            <h3>Order Confirmation</h3>
                            <p>Hello {user.UserName},</p>
                            <p>Your order #{order.Id} has been placed successfully!</p>
                            <p><b>Total:</b> ${order.TotalPrice}</p>
                            <p><b>Shipping to:</b> {city}, {street}</p>";

                        await _emailService.SendEmailAsync(user.Email, subject, body);
                    }
                }
                catch (Exception ex)
                {
                    // Log error but don't interrupt the user
                    Console.WriteLine($"Email Service Error: {ex.Message}");
                }
            });

            return order.Id;
        }

        public async Task<IEnumerable<object>> GetUserOrdersAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.AppUserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new {
                    o.Id,
                    o.OrderDate,
                    o.TotalPrice,
                    o.Status,
                    Items = o.OrderItems.Select(oi => new {
                        ProductName = oi.Product!.Name,
                        oi.Quantity,
                        oi.Price
                    })
                }).ToListAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<object>> GetAllOrdersForAdminAsync()
        {
            return await _context.Orders
                .Include(o => o.AppUser)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new {
                    o.Id,
                    Customer = o.AppUser!.UserName,
                    o.TotalPrice,
                    o.Status,
                    o.OrderDate,
                    Address = $"{o.City}, {o.StreetAddress}",
                    o.PhoneNumber
                }).ToListAsync();
        }
    }
}