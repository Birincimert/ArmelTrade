using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArmelTrade.Domain.Entities;

// Application katmanı, veritabanı erişiminin sözleşmesini tanımlar.
// Domain Entity'leri ile çalışır.
namespace ArmelTrade.Application.Repositories
{
    /// <summary>
    /// Ürün Repository - Domain odaklı veri erişim sözleşmesi
    /// DDD: Repository Pattern - Aggregate Root (Product) için veri erişim soyutlaması
    /// </summary>
    public interface IProductRepository
    {
        // Temel CRUD
        Task<IEnumerable<Product>> GetAllAsync();
        Task<IEnumerable<Product>> GetActiveAsync();
        Task<IEnumerable<Product>> GetFeaturedAsync();
        Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<Product>> GetBySubCategoryIdAsync(int subCategoryId);
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetByIdWithDetailsAsync(int id);
        Task<int> AddAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);

        // Public Context için metodlar (Öne çıkan ürünler, detaylı sorgular)
        Task<IEnumerable<Product>> GetAllActiveProductsWithDetailsAsync();
        Task<Product?> GetByIdWithAllDetailsAsync(int id);
        Task<IEnumerable<Product>> GetFeaturedProductsWithDetailsAsync(int count = 8);
        
        // Kategori İşlemleri
        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        // Sorgu İşlemleri
        Task<bool> ExistsAsync(int id);
        Task<bool> ProductCodeExistsAsync(string? productCode, int? excludeId = null);
    }
}