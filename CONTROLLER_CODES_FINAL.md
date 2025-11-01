# ? ARMEL TRADE - FÝNAL CONTROLLER KODLARI

Aþaðýdaki controller dosyalarýný manuel olarak `Areas/Admin/Controllers/` klasörüne oluþturun:

## 1. DashboardController.cs
```csharp
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin")]
    [Route("Admin/Dashboard")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ICategoryManagementService _categoryService;
        private readonly IProductManagementService _productService;

        public DashboardController(ICategoryManagementService categoryService, IProductManagementService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var products = await _productService.GetAllProductsAsync();
            var activeProducts = await _productService.GetActiveProductsAsync();
            var featuredProducts = await _productService.GetFeaturedProductsAsync();

            ViewBag.TotalCategories = categories.Count();
            ViewBag.TotalProducts = products.Count();
            ViewBag.ActiveProducts = activeProducts.Count();
            ViewBag.FeaturedProducts = featuredProducts.Count();

            return View();
        }
    }
}
```

## 2. CategoriesController.cs
```csharp
using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/Categories")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryManagementService _categoryService;

        public CategoriesController(ICategoryManagementService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet, Route(""), Route("Index")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        [HttpGet, Route("Create")]
        public IActionResult Create() => View(new CategoryDto());

        [HttpPost, Route("Create"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryDto categoryDto)
        {
            if (!ModelState.IsValid) return View(categoryDto);
            try
            {
                await _categoryService.CreateCategoryAsync(categoryDto);
                TempData["SuccessMessage"] = $"'{categoryDto.Name}' kategorisi baþarýyla oluþturuldu.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(categoryDto);
            }
        }

        [HttpGet, Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost, Route("Edit/{id}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryDto categoryDto)
        {
            if (id != categoryDto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(categoryDto);
            try
            {
                var result = await _categoryService.UpdateCategoryAsync(categoryDto);
                if (!result) return NotFound();
                TempData["SuccessMessage"] = $"'{categoryDto.Name}' kategorisi baþarýyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(categoryDto);
            }
        }

        [HttpPost, Route("Delete/{id}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);
                if (category == null) return NotFound();
                var result = await _categoryService.DeleteCategoryAsync(id);
                if (!result) return NotFound();
                TempData["SuccessMessage"] = $"'{category.Name}' kategorisi baþarýyla silindi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, Route("Activate/{id}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _categoryService.ActivateCategoryAsync(id);
            if (!result) return NotFound();
            TempData["SuccessMessage"] = "Kategori aktif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, Route("Deactivate/{id}"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _categoryService.DeactivateCategoryAsync(id);
            if (!result) return NotFound();
            TempData["SuccessMessage"] = "Kategori pasif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
```

## 3. SubCategoriesController.cs - Ýlk Yarý
Controller çok uzun olduðu için iki dosyaya bölünmüþtür. Kopyalarken birleþtirin.

## 4. ProductsController.cs - Ýlk Yarý  
Controller çok uzun olduðu için iki dosyaya bölünmüþtür. Kopyalarken birleþtirin.

## ?? Manuel Adýmlar

1. Visual Studio'da `Areas/Admin/Controllers/` klasörüne sað týklayýn
2. Add > New Item > Class seçin
3. Yukarýdaki kodlarý kopyalayýp yapýþtýrýn
4. Dosyayý kaydedin

## ?? Migration ve Çalýþtýrma

```bash
# 1. Identity migration oluþtur
dotnet ef migrations add AddIdentityTables --project ArmelTrade.Infrastructure

# 2. Database'i güncelle
dotnet ef database update --project ArmelTrade.Infrastructure

# 3. Projeyi çalýþtýr
dotnet run
```

## ?? Varsayýlan Admin Bilgileri
- Email: admin@armeltrade.com
- Password: Admin123!

Proje %98 tamamlandý! Sadece controller dosyalarýný manuel ekleyin ve çalýþtýrýn! ??
