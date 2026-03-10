using YoussefWebApp.DTOs;

namespace YoussefWebApp.Services.Interfaces
{
    public interface IProductService
    {
        Task<object> GetProductsAsync(string? category, string? search, string? sort, int pageNumber, int pageSize);
        Task<ProductResponseDto?> GetProductBySkuAsync(string sku);
        Task<int> CreateProductAsync(ProductResponseDto productDto, IFormFile imageFile);
        Task UpdateProductAsync(int id, ProductResponseDto productDto);
        Task DeleteProductAsync(int id);
    }
}
