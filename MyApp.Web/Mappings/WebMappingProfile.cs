using AutoMapper;
using MyApp.Application.DTOs;
using MyApp.Web.ViewModels;

namespace MyApp.Web.Mappings;

public class WebMappingProfile : Profile
{
    public WebMappingProfile()
    {
        CreateMap<ProductDto, ProductViewModel>().ReverseMap();
        CreateMap<ProductViewModel, CreateProductDto>();
        CreateMap<ProductViewModel, UpdateProductDto>();
        CreateMap<CategoryDto, CategoryViewModel>().ReverseMap();
        CreateMap<CategoryViewModel, CreateCategoryDto>();
        CreateMap<CategoryViewModel, UpdateCategoryDto>();
    }
}
