using ArmelTrade.Application.Services;
using ArmelTrade.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.Extensions.Logging; // Logger için gerekli
using System.Threading.Tasks;
using System; // Exception için gerekli
using System.Collections.Generic; // List için gerekli
using ArmelTrade.Application.DTOs;

namespace ArmelTrade.Controllers
{
    public class HomeController : Controller
    {
        // 1. Alan Tanýmlarý (Tekrar yok)
        private readonly IProductService _productService;
        private readonly ILogger<HomeController> _logger; // Logger'ý koruyoruz

        // 2. Birleþtirilmiþ Constructor (Hem Service hem Logger alýr)
        public HomeController(IProductService productService, ILogger<HomeController> logger)
        {
            _productService = productService; // Bizim servisimiz
            _logger = logger; // Orijinal Logger
        }

        /// <summary>
        /// Ana Sayfa - Öne çýkan ürünleri gösterir
        /// DDD: Public bounded context - Müþterilere yönelik görünüm
        /// </summary>
        public async Task<IActionResult> Index()
        {
            try
            {
                // Öne çýkan ürünleri getir (IsFeatured = true)
                var featuredProducts = await _productService.GetFeaturedProductsAsync();
                return View(featuredProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ana sayfa yüklenirken hata oluþtu");
                // Hata durumunda boþ liste gönder
                return View(new List<ArmelTrade.Application.DTOs.ProductListDto>());
            }
        }

        /// <summary>
        /// Tüm Ürünler - Kategoriye ve Alt Kategoriye göre filtreleme opsiyonel
        /// DDD: GetAllProductsAsync, GetProductsByCategoryAsync, GetProductsBySubCategoryAsync
        /// </summary>
        public async Task<IActionResult> Products(int? categoryId, int? subCategoryId)
        {
            try
            {
                IEnumerable<ProductListDto> products;
                
                if (subCategoryId.HasValue)
                {
                    // Alt kategoriye göre filtrele
                    products = await _productService.GetProductsBySubCategoryAsync(subCategoryId.Value);
                }
                else if (categoryId.HasValue)
                {
                    // Kategoriye göre filtrele (alt kategoriler dahil)
                    products = await _productService.GetProductsByCategoryAsync(categoryId.Value);
                }
                else
                {
                    // Tüm ürünleri getir
                    products = await _productService.GetAllProductsAsync();
                }

                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürünler yüklenirken hata oluþtu");
                // Hata durumunda boþ liste gönder
                return View(new List<ProductListDto>());
            }
        }

        /// <summary>
        /// Ürün Detay Sayfasý
        /// DDD: GetProductDetailAsync - Domain Service metodunu kullanýr
        /// </summary>
        public async Task<IActionResult> ProductDetail(int id)
        {
            try
            {
                var product = await _productService.GetProductDetailAsync(id);
                
                if (product == null)
                {
                    _logger.LogWarning("Ürün bulunamadý: {ProductId}", id);
                    return NotFound();
                }

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ürün detayý yüklenirken hata oluþtu: {ProductId}", id);
                return NotFound();
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /// <summary>
        /// Ýletiþim Sayfasý GET
        /// </summary>
        public IActionResult Contact()
        {
            return View();
        }

        /// <summary>
        /// Ýletiþim Formu POST
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactFormDto contactForm)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Lütfen tüm alanlarý doldurun.";
                return View();
            }

            try
            {
                // TODO: Email gönderme servisi entegre edilecek
                _logger.LogInformation("Yeni contact formu: {Email}", contactForm.Email);

                TempData["SuccessMessage"] = "Mesajýnýz baþarýyla gönderildi. En kýsa zamanda sizinle iletiþime geçeceðiz.";
                return RedirectToAction(nameof(Contact));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Contact formu gönderilirken hata oluþtu");
                TempData["ErrorMessage"] = "Mesaj gönderilemedi. Lütfen daha sonra tekrar deneyin.";
                return View();
            }
        }

        /// <summary>
        /// Hakkýmýzda Sayfasý
        /// </summary>
        public IActionResult About()
        {
            return View();
        }

        /// <summary>
        /// Ürün Arama (AJAX için)
        /// DDD: SearchProducts - Müþteriye yönelik arama servisi
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> SearchProducts(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 3)
                return Json(new List<object>());

            var products = await _productService.SearchProductsAsync(q);
            
            // AJAX sonuçlarý için JSON dön
            var results = products.Take(8).Select(p => new
            {
                id = p.Id,
                name = p.Name,
                image = p.PrimaryImagePath,
                category = p.CategoryName,
                code = p.ProductCode ?? ""
            });

            return Json(results);
        }

        /// <summary>
        /// Arama Sonuçlarý Sayfasý
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> SearchResults(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 3)
                return View(Enumerable.Empty<ProductListDto>());

            var products = await _productService.SearchProductsAsync(q);
            ViewBag.SearchQuery = q;
            return View(products);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
