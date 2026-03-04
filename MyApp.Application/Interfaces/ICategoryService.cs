using MyApp.Application.DTOs;

namespace MyApp.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
    Task<CategoryDto?> GetCategoryByIdAsync(int id);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, string userId);
    Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, string userId);
    Task DeleteCategoryAsync(int id);
}
