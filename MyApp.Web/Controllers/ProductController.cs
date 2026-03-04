using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MyApp.Application.DTOs;
using MyApp.Application.Interfaces;
using MyApp.Web.ViewModels;

namespace MyApp.Web.Controllers;

[Authorize]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public ProductController(IProductService productService, ICategoryService categoryService, IMapper mapper)
    {
        _productService = productService;
        _categoryService = categoryService;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllProductsAsync();
        var viewModels = _mapper.Map<IEnumerable<ProductViewModel>>(products);
        return View(viewModels);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        var vm = _mapper.Map<ProductViewModel>(product);
        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        var vm = new ProductViewModel();
        await PopulateCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(vm);
            return View(vm);
        }
        var dto = _mapper.Map<CreateProductDto>(vm);
        await _productService.CreateProductAsync(dto, User.Identity?.Name ?? "");
        TempData["Success"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        var vm = _mapper.Map<ProductViewModel>(product);
        await PopulateCategoriesAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(vm);
            return View(vm);
        }
        var dto = _mapper.Map<UpdateProductDto>(vm);
        await _productService.UpdateProductAsync(id, dto, User.Identity?.Name ?? "");
        TempData["Success"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null) return NotFound();
        var vm = _mapper.Map<ProductViewModel>(product);
        return View(vm);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _productService.DeleteProductAsync(id);
        TempData["Success"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateCategoriesAsync(ProductViewModel vm)
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        vm.Categories = categories.Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name }).ToList();
    }
}
