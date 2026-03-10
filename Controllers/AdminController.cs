using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YoussefWebApp.DTOs;
using YoussefWebApp.Services.Interfaces;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;

    public AdminController(IProductService productService, IOrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    // --- إدارة المنتجات ---
    [HttpPut("products/{id}")]
    public async Task<IActionResult> UpdateProduct(int id, ProductResponseDto dto)
    {
        await _productService.UpdateProductAsync(id, dto);
        return Ok(new { Message = "Product Updated" });
    }

    [HttpDelete("products/{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _productService.DeleteProductAsync(id);
        return Ok(new { Message = "Product Deleted" });
    }

    // --- إدارة الطلبات ---
    [HttpGet("orders")]
    public async Task<IActionResult> GetOrders()
    {
        var orders = await _orderService.GetAllOrdersForAdminAsync();
        return Ok(orders);
    }

    [HttpPatch("orders/{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] string status)
    {
        var result = await _orderService.UpdateOrderStatusAsync(id, status);
        if (!result) return NotFound();
        return Ok(new { Message = $"Order status changed to {status}" });
    }
}