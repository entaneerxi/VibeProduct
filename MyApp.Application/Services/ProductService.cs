using AutoMapper;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Domain.Entities;

namespace MyApp.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
    {
        var products = await _unitOfWork.Products.FindAsync(p => !p.IsDeleted);
        return _mapper.Map<IEnumerable<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.Id == id && !p.IsDeleted);
        var product = products.FirstOrDefault();
        return product == null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, string userId)
    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedAt = DateTime.UtcNow;
        product.CreatedBy = userId;
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, string userId)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.Id == id && !p.IsDeleted);
        var product = products.FirstOrDefault() ?? throw new KeyNotFoundException($"Product {id} not found");
        _mapper.Map(dto, product);
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = userId;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.Id == id && !p.IsDeleted);
        var product = products.FirstOrDefault() ?? throw new KeyNotFoundException($"Product {id} not found");
        product.IsDeleted = true;
        product.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }
}
