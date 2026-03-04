using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllProductsAsync();
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto, string userId);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, string userId);
    Task DeleteProductAsync(int id);
}
