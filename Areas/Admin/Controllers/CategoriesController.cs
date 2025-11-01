using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    /// <summary>
    /// Categories Controller - Kategori Yönetimi
    /// DDD: Category Aggregate Root yönetimi
    /// Ubiquitous Language: Category, CreateCategory, UpdateCategory, ActivateCategory, DeactivateCategory
    /// </summary>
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

        // GET: Admin/Categories
        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        // GET: Admin/Categories/Create
        [HttpGet]
        [Route("Create")]
        public IActionResult Create() => View(new CategoryDto());

        // POST: Admin/Categories/Create
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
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

        // GET: Admin/Categories/Edit/5
        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Admin/Categories/Edit/5
        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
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

        // POST: Admin/Categories/Delete/5
        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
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

        // POST: Admin/Categories/Activate/5
        [HttpPost]
        [Route("Activate/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _categoryService.ActivateCategoryAsync(id);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Kategori aktif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/Categories/Deactivate/5
        [HttpPost]
        [Route("Deactivate/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _categoryService.DeactivateCategoryAsync(id);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Kategori pasif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
