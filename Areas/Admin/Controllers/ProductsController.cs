using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArmelTrade.Areas.Admin.Controllers
{
    /// <summary>
    /// Products Controller - Ürün Yönetimi
    /// DDD: Product Aggregate Root yönetimi (ProductImage child entity ile)
    /// Ubiquitous Language: Product, ProductImage, CreateProduct, MarkAsFeatured, UploadImage
    /// </summary>
    [Area("Admin")]
    [Route("Admin/Products")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly IProductManagementService _productService;
        private readonly ICategoryManagementService _categoryService;
        private readonly ISubCategoryManagementService _subCategoryService;
        private readonly IProductImageManagementService _imageService;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(
            IProductManagementService productService,
            ICategoryManagementService categoryService,
            ISubCategoryManagementService subCategoryService,
            IProductImageManagementService imageService,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _subCategoryService = subCategoryService;
            _imageService = imageService;
            _environment = environment;
        }

        // GET: Admin/Products or Admin/Products?categoryId=1&subCategoryId=2
        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(int? categoryId, int? subCategoryId)
        {
            IEnumerable<ProductDto> products;

            if (subCategoryId.HasValue)
            {
                products = await _productService.GetProductsBySubCategoryIdAsync(subCategoryId.Value);
                var subCategory = await _subCategoryService.GetSubCategoryByIdAsync(subCategoryId.Value);
                ViewBag.FilterName = $"Alt Kategori: {subCategory?.Name}";
                ViewBag.SelectedSubCategoryId = subCategoryId.Value.ToString();
            }
            else if (categoryId.HasValue)
            {
                products = await _productService.GetProductsByCategoryIdAsync(categoryId.Value);
                var category = await _categoryService.GetCategoryByIdAsync(categoryId.Value);
                ViewBag.FilterName = $"Kategori: {category?.Name}";
                ViewBag.SelectedCategoryId = categoryId.Value.ToString();
            }
            else
            {
                products = await _productService.GetAllProductsAsync();
            }

            // ? SORUN 3 ÇÖZÜMÜ: Dropdown'larý doldur
            await PopulateFilterDropdowns(categoryId, subCategoryId);

            return View(products);
        }

        // GET: Admin/Products/Create
        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new ProductDto());
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(productDto);
            }

            try
            {
                var productId = await _productService.CreateProductAsync(productDto);
                TempData["SuccessMessage"] = $"'{productDto.Name}' ürünü baþarýyla oluþturuldu.";
                return RedirectToAction(nameof(EditImages), new { id = productId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateDropdowns();
                return View(productDto);
            }
        }

        // GET: Admin/Products/Edit/5
        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            await PopulateDropdowns(product.CategoryId);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDto productDto)
        {
            if (id != productDto.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await PopulateDropdowns(productDto.CategoryId);
                return View(productDto);
            }

            try
            {
                var result = await _productService.UpdateProductAsync(productDto);
                if (!result) return NotFound();

                TempData["SuccessMessage"] = $"'{productDto.Name}' ürünü baþarýyla güncellendi.";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
                await PopulateDropdowns(productDto.CategoryId);
                return View(productDto);
            }
        }

        // GET: Admin/Products/EditImages/5
        [HttpGet]
        [Route("EditImages/{id}")]
        public async Task<IActionResult> EditImages(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            var images = await _imageService.GetImagesByProductIdAsync(id);
            ViewBag.Product = product;
            return View(images);
        }

        // POST: Admin/Products/UploadImage/5
        [HttpPost]
        [Route("UploadImage/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(int id, IFormFile file, string altText, bool isPrimary = false)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Lütfen bir görsel seçin.";
                return RedirectToAction(nameof(EditImages), new { id });
            }

            string fileName = null;
            
            try
            {
                // 1. FÝZÝKSEL DOSYA ÝÞLEMLERÝ (Infrastructure Concern - Controller'da)
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "products");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Benzersiz dosya adý oluþtur
                fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var fullPath = Path.Combine(uploadPath, fileName);

                // DEBUG LOG
                Console.WriteLine($"[UPLOAD DEBUG] FileName: {fileName}");
                Console.WriteLine($"[UPLOAD DEBUG] FullPath: {fullPath}");

                // Fiziksel dosyayý kaydet
                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Dosyanýn kaydedildiðini doðrula
                if (System.IO.File.Exists(fullPath))
                {
                    Console.WriteLine($"[UPLOAD DEBUG] File saved successfully! Size: {new FileInfo(fullPath).Length} bytes");
                }
                else
                {
                    throw new Exception("Dosya kaydedilemedi!");
                }

                // 2. DOMAIN LOGÝC (Service'de - fileName controller'dan geliyor)
                var imageId = await _imageService.UploadProductImageAsync(id, fileName, altText, isPrimary);
                
                Console.WriteLine($"[UPLOAD DEBUG] Image saved to DB with ID: {imageId}");
                Console.WriteLine($"[UPLOAD DEBUG] Expected path in DB: /uploads/products/{fileName}");
                
                TempData["SuccessMessage"] = $"Görsel baþarýyla yüklendi: {fileName}";
            }
            catch (InvalidOperationException ex)
            {
                // Business rule hatasý
                TempData["ErrorMessage"] = ex.Message;
                Console.WriteLine($"[UPLOAD ERROR] Business rule: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Genel hata
                TempData["ErrorMessage"] = $"Görsel yüklenirken hata oluþtu: {ex.Message}";
                Console.WriteLine($"[UPLOAD ERROR] Exception: {ex.Message}");
                Console.WriteLine($"[UPLOAD ERROR] StackTrace: {ex.StackTrace}");
                
                // Eðer dosya kaydedildiyse ama DB'ye yazýlamadýysa, dosyayý sil
                if (!string.IsNullOrEmpty(fileName))
                {
                    var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "products");
                    var fullPath = Path.Combine(uploadPath, fileName);
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                        Console.WriteLine($"[UPLOAD ERROR] Orphan file deleted: {fileName}");
                    }
                }
            }

            return RedirectToAction(nameof(EditImages), new { id });
        }

        // POST: Admin/Products/DeleteImage/5
        [HttpPost]
        [Route("DeleteImage/{imageId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int imageId, int productId)
        {
            try
            {
                var image = await _imageService.GetImageByIdAsync(imageId);
                if (image == null) return NotFound();

                // ? SORUN 4 ÇÖZÜMÜ: Doðru yol uploads/products
                var fileName = Path.GetFileName(image.FilePath);
                var fullPath = Path.Combine(_environment.WebRootPath, "uploads", "products", fileName);
                if (System.IO.File.Exists(fullPath))
                    System.IO.File.Delete(fullPath);

                // Domain'den sil
                await _imageService.DeleteImageAsync(imageId);
                TempData["SuccessMessage"] = "Görsel baþarýyla silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Görsel silinirken hata oluþtu: {ex.Message}";
            }

            return RedirectToAction(nameof(EditImages), new { id = productId });
        }

        // POST: Admin/Products/SetPrimaryImage
        [HttpPost]
        [Route("SetPrimaryImage")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPrimaryImage(int imageId, int productId)
        {
            var result = await _imageService.SetAsPrimaryImageAsync(imageId, productId);
            if (!result) return NotFound();

            TempData["SuccessMessage"] = "Ana görsel ayarlandý.";
            return RedirectToAction(nameof(EditImages), new { id = productId });
        }

        // POST: Admin/Products/Delete/5
        [HttpPost]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                if (product == null) return NotFound();

                // Tüm görselleri sil
                var images = await _imageService.GetImagesByProductIdAsync(id);
                foreach (var image in images)
                {
                    var fileName = Path.GetFileName(image.FilePath);
                    // ? SORUN 4 ÇÖZÜMÜ: Doðru yol uploads/products
                    var fullPath = Path.Combine(_environment.WebRootPath, "uploads", "products", fileName);
                    if (System.IO.File.Exists(fullPath))
                        System.IO.File.Delete(fullPath);
                }

                // Ürünü sil
                var result = await _productService.DeleteProductAsync(id);
                if (!result) return NotFound();

                TempData["SuccessMessage"] = $"'{product.Name}' ürünü baþarýyla silindi.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ürün silinirken hata oluþtu: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Admin/Products/ToggleFeatured/5
        [HttpPost]
        [Route("ToggleFeatured/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            if (product.IsFeatured)
                await _productService.UnmarkProductAsFeaturedAsync(id);
            else
                await _productService.MarkProductAsFeaturedAsync(id);

            return RedirectToAction(nameof(Index));
        }

        // Helper: Dropdown'larý doldur
        private async Task PopulateDropdowns(int? selectedCategoryId = null)
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);

            if (selectedCategoryId.HasValue)
            {
                var subCategories = await _subCategoryService.GetSubCategoriesByCategoryIdAsync(selectedCategoryId.Value);
                ViewBag.SubCategories = new SelectList(subCategories, "Id", "Name");
            }
            else
            {
                ViewBag.SubCategories = new SelectList(Enumerable.Empty<SubCategoryDto>(), "Id", "Name");
            }
        }

        // ? SORUN 3 ÇÖZÜMÜ: Filtreleme için dropdown'larý doldur
        private async Task PopulateFilterDropdowns(int? selectedCategoryId = null, int? selectedSubCategoryId = null)
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();
            ViewBag.Categories = categories.Select(c => new { Id = c.Id, Name = c.Name }).ToList();

            if (selectedCategoryId.HasValue)
            {
                var subCategories = await _subCategoryService.GetSubCategoriesByCategoryIdAsync(selectedCategoryId.Value);
                ViewBag.SubCategories = subCategories.Select(s => new { Id = s.Id, Name = s.Name }).ToList();
            }
            else if (selectedSubCategoryId.HasValue)
            {
                // Alt kategoriden kategoriyi bul
                var subCategory = await _subCategoryService.GetSubCategoryByIdAsync(selectedSubCategoryId.Value);
                if (subCategory != null)
                {
                    var subCategories = await _subCategoryService.GetSubCategoriesByCategoryIdAsync(subCategory.CategoryId);
                    ViewBag.SubCategories = subCategories.Select(s => new { Id = s.Id, Name = s.Name }).ToList();
                }
            }
            else
            {
                ViewBag.SubCategories = new List<dynamic>();
            }
        }
    }
}
