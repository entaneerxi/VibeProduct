using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Interfaces;

namespace MyApp.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public HomeController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        var categories = await _categoryService.GetAllCategoriesAsync();
        ViewBag.TotalProducts = products.Count();
        ViewBag.TotalCategories = categories.Count();
        ViewBag.ActiveProducts = products.Count(p => p.IsActive);
        ViewBag.RecentProducts = products.OrderByDescending(p => p.CreatedAt).Take(5);
        return View();
    }
}
