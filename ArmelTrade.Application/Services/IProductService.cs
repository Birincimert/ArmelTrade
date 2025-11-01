using ArmelTrade.Application.DTOs;
using ArmelTrade.Application.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Application katmanı arayüzü (SÖZLEŞME)
// Dış katmanlar bu arayüzü kullanarak Application katmanıyla konuşur.
namespace ArmelTrade.Application.Services
{
    /// <summary>
    /// Public Product Service Interface
    /// DDD: Public Bounded Context için servis sözleşmesi
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Öne çıkan ürünleri getir (Anasayfa için)
        /// </summary>
        Task<IEnumerable<ProductListDto>> GetFeaturedProductsAsync();
        
        /// <summary>
        /// Tüm aktif ürünleri getir
        /// </summary>
        Task<IEnumerable<ProductListDto>> GetAllProductsAsync();
        
        /// <summary>
        /// Kategoriye göre ürünleri getir
        /// </summary>
        Task<IEnumerable<ProductListDto>> GetProductsByCategoryAsync(int categoryId);
        
        /// <summary>
        /// Alt kategoriye göre ürünleri getir
        /// </summary>
        Task<IEnumerable<ProductListDto>> GetProductsBySubCategoryAsync(int subCategoryId);
        
        /// <summary>
        /// Ürün detayını getir (Görsellerle birlikte)
        /// </summary>
        Task<ProductDetailDto?> GetProductDetailAsync(int id);
        
        /// <summary>
        /// Tüm kategorileri getir
        /// </summary>
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();

        /// <summary>
        /// Ürünleri adına göre ara
        /// DDD: SearchProducts - Ubiquitous Language
        /// </summary>
        Task<IEnumerable<ProductListDto>> SearchProductsAsync(string query);
        
        // Admin için metodlar
        Task AddProductAsync(ProductCreateDto productDto);
        Task<ProductUpdateDto?> GetProductForUpdateAsync(int id);
    }
}