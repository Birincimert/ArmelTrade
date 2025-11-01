using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArmelTrade.Areas.Admin.Controllers
{
    /// <summary>
    /// SubCategories Controller - Alt Kategori Yönetimi
    /// DDD: SubCategory Entity yönetimi (Category'nin child aggregate'i)
    /// Ubiquitous Language: SubCategory, ParentCategory, CreateSubCategory, ActivateSubCategory
    /// </summary>
    [Area("Admin")]
    [Route("Admin/SubCategories")]
    [Authorize(Roles = "Admin")]
    public class SubCategoriesController : Controller
    {
        private readonly ISubCategoryManagementService _subCategoryService;
        private readonly ICategoryManagementService _categoryService;

        public SubCategoriesController(
            ISubCategoryManagementService subCategoryService,
            ICategoryManagementService categoryService)
        {
            _subCategoryService = subCategoryService;
            _categoryService = categoryService;
        }

        // GET: Admin/SubCategories or Admin/SubCategories?categoryId=1
        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(int? categoryId)
        {
            IEnumerable<SubCategoryDto> subCategories;

            if (categoryId.HasValue)
            {
                subCategories = await _subCategoryService.GetSubCategoriesByCategoryIdAsync(categoryId.Value);
                var category = await _categoryService.GetCategoryByIdAsync(categoryId.Value);
                ViewBag.CategoryName = category?.Name;
            }
            else
            {
                subCategories = await _subCategoryService.GetAllSubCategoriesAsync();
            }

            ViewBag.CategoryId = categoryId;
            return View(subCategories);
        }

        // GET: Admin/SubCategories/Create?categoryId=1
        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create(int? categoryId)
        {
            await PopulateCategoriesDropdown();
            
            var model = new SubCategoryDto();
            if (categoryId.HasValue)
                model.CategoryId = categoryId.Value;

            return View(model);
        }

        // POST: Admin/SubCategories/Create
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubCategoryDto subCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropdown();
                return View(subCategoryDto);
            }

            try
            {
                await _subCategoryService.CreateSubCategoryAsync(subCategoryDto);
                TempData["SuccessMessage"] = $"'{subCategoryDto.Name}' alt kategorisi baþarýyla oluþturuldu.";
                return RedirectToAction(nameof(Index), new { categoryId = subCategoryDto.CategoryId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateCategoriesDropdown();
                return View(subCategoryDto);
            }
        }

        // GET: Admin/SubCategories/Edit/5
        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var subCategory = await _subCategoryService.GetSubCategoryByIdAsync(id);
            if (subCategory == null) return NotFound();

            await PopulateCategoriesDropdown();
            return View(subCategory);
        }

        // POST: Admin/SubCategories/Edit/5
        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SubCategoryDto subCategoryDto)
        {
            if (id != subCategoryDto.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesDropdown();
                return View(subCategoryDto);
            }

            try
            {
                var result = await _subCategoryService.UpdateSubCategoryAsync(subCategoryDto);
                if (!result) return NotFound();

                TempData["SuccessMessage"] = $"'{subCategoryDto.Name}' alt kategorisi baþarýyla güncellendi.";
                return RedirectToAction(nameof(Index), new { categoryId = subCategoryDto.CategoryId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateCategoriesDropdown();
                return View(subCategoryDto);
            }
        }

        // POST: Admin/SubCategories/Delete/5
        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var subCategory = await _subCategoryService.GetSubCategoryByIdAsync(id);
                if (subCategory == null) return NotFound();

                var categoryId = subCategory.CategoryId;
                var result = await _subCategoryService.DeleteSubCategoryAsync(id);
                
                if (!result) return NotFound();

                TempData["SuccessMessage"] = $"'{subCategory.Name}' alt kategorisi baþarýyla silindi.";
                return RedirectToAction(nameof(Index), new { categoryId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/SubCategories/Activate/5
        [HttpPost]
        [Route("Activate/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var result = await _subCategoryService.ActivateSubCategoryAsync(id);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Alt kategori aktif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Admin/SubCategories/Deactivate/5
        [HttpPost]
        [Route("Deactivate/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _subCategoryService.DeactivateSubCategoryAsync(id);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Alt kategori pasif hale getirildi.";
            return RedirectToAction(nameof(Index));
        }

        // AJAX: Admin/SubCategories/GetByCategory/1
        [HttpGet]
        [Route("GetByCategory/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var subCategories = await _subCategoryService.GetSubCategoriesByCategoryIdAsync(categoryId);
            return Json(subCategories.Select(sc => new { id = sc.Id, name = sc.Name }));
        }

        // Helper: Kategori dropdown doldurucu
        private async Task PopulateCategoriesDropdown()
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
    }
}
