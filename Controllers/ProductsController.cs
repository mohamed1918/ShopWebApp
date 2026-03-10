using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YoussefWebApp.DTOs;
using YoussefWebApp.Services.Interfaces;

namespace YoussefWebApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        // Corrected Constructor Name to match the Class Name
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // 1. Get all products with (Filtering, Searching, Sorting, and Pagination)
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? category,
            [FromQuery] string? search,
            [FromQuery] string? sort,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _productService.GetProductsAsync(category, search, sort, pageNumber, pageSize);
            return Ok(result);
        }

        // 2. Get a single product by SKU (Useful for Barcode Scanners)
        [HttpGet("scan/{sku}")]
        public async Task<IActionResult> GetBySku(string sku)
        {
            var product = await _productService.GetProductBySkuAsync(sku);
            if (product == null)
            {
                return NotFound(new { Message = "Product not found in inventory." });
            }

            return Ok(product);
        }

        // 3. Create a new product (Admin Only)
        // Handles multipart/form-data for image uploads
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] ProductResponseDto productDto, IFormFile imageFile)
        {
            try
            {
                var productId = await _productService.CreateProductAsync(productDto, imageFile);
                return Ok(new { Message = "Product created successfully!", ProductId = productId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // 4. Update an existing product (Admin Only)
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductResponseDto productDto)
        {
            await _productService.UpdateProductAsync(id, productDto);
            return Ok(new { Message = "Product updated successfully." });
        }

        // 5. Delete a product (Admin Only)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteProductAsync(id);
            return Ok(new { Message = "Product deleted successfully." });
        }
    }
}