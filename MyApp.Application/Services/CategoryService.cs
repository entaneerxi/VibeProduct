using AutoMapper;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
    {
        var categories = await _unitOfWork.Categories.FindAsync(c => !c.IsDeleted);
        return _mapper.Map<IEnumerable<CategoryDto>>(categories);
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
    {
        var categories = await _unitOfWork.Categories.FindAsync(c => c.Id == id && !c.IsDeleted);
        var category = categories.FirstOrDefault();
        return category == null ? null : _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, string userId)
    {
        var category = _mapper.Map<Category>(dto);
        category.CreatedAt = DateTime.UtcNow;
        category.CreatedBy = userId;
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateCategoryAsync(int id, UpdateCategoryDto dto, string userId)
    {
        var categories = await _unitOfWork.Categories.FindAsync(c => c.Id == id && !c.IsDeleted);
        var category = categories.FirstOrDefault() ?? throw new KeyNotFoundException($"Category {id} not found");
        _mapper.Map(dto, category);
        category.UpdatedAt = DateTime.UtcNow;
        category.UpdatedBy = userId;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var categories = await _unitOfWork.Categories.FindAsync(c => c.Id == id && !c.IsDeleted);
        var category = categories.FirstOrDefault() ?? throw new KeyNotFoundException($"Category {id} not found");
        category.IsDeleted = true;
        category.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
    }
}
