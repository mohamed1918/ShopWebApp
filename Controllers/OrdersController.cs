using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        // بنحقن الـ Service بدل الـ Context
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // 1. عمل طلب جديد (Checkout)
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout(string city, string street, string phone)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var orderId = await _orderService.CreateOrderAsync(userId, city, street, phone);

            if (orderId == 0) return BadRequest(new { Message = "سلتك فاضية يا يوسف، ضيف منتجات الأول!" });

            return Ok(new { Message = "تم عمل الطلب بنجاح!", OrderId = orderId });
        }

        // 2. عرض تاريخ طلبات اليوزر
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var orders = await _orderService.GetUserOrdersAsync(userId);

            return Ok(orders);
        }
    }
}