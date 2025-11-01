using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    /// <summary>
    /// Dashboard Controller - Admin Panel Ana Sayfa
    /// DDD: Management bounded context - Ýstatistikler ve özet bilgiler
    /// Ubiquitous Language: Dashboard, Statistics, Overview
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ICategoryManagementService _categoryService;
        private readonly IProductManagementService _productService;

        public DashboardController(
            ICategoryManagementService categoryService,
            IProductManagementService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        /// <summary>
        /// Dashboard Ana Sayfasý
        /// Ubiquitous Language: Toplam kategori, ürün, aktif ürün, öne çýkan ürün sayýlarý
        /// </summary>
        public async Task<IActionResult> Index()
        {
            // Domain'den aggregate'leri çek
            var categories = await _categoryService.GetAllCategoriesAsync();
            var products = await _productService.GetAllProductsAsync();
            var activeProducts = await _productService.GetActiveProductsAsync();
            var featuredProducts = await _productService.GetFeaturedProductsAsync();

            // Ýstatistikleri ViewBag'e aktar
            ViewBag.TotalCategories = categories.Count();
            ViewBag.TotalProducts = products.Count();
            ViewBag.ActiveProducts = activeProducts.Count();
            ViewBag.FeaturedProducts = featuredProducts.Count();

            return View();
        }
    }
}
