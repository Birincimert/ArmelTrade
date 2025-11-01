using ArmelTrade.Application.DTOs.Admin;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Ürün Yönetim Servisi - Ubiquitous Language uyumlu
    /// Ürünleri yönetmek için domain odaklý operasyonlar
    /// </summary>
    public interface IProductManagementService
    {
        // Ürün Listeleme 
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<IEnumerable<ProductDto>> GetProductsByCategoryIdAsync(int categoryId);
        Task<IEnumerable<ProductDto>> GetProductsBySubCategoryIdAsync(int subCategoryId);
        Task<IEnumerable<ProductDto>> GetActiveProductsAsync();
        Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);

        // Ürün CRUD Operasyonlarý
        Task<int> CreateProductAsync(ProductDto productDto);
        Task<bool> UpdateProductAsync(ProductDto productDto);
        Task<bool> DeleteProductAsync(int id);

        // Ürün Durumu Yönetimi
        Task<bool> ActivateProductAsync(int id);
        Task<bool> DeactivateProductAsync(int id);
        Task<bool> MarkProductAsFeaturedAsync(int id);
        Task<bool> UnmarkProductAsFeaturedAsync(int id);

        // Ürün Sýralama
        Task<bool> ReorderProductsAsync(Dictionary<int, int> productOrders);

        // Doðrulama
        Task<bool> IsProductCodeUniqueAsync(string? productCode, int? excludeId = null);
    }
}
