using ArmelTrade.Application.DTOs.Admin;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Kategori Yönetim Servisi - Ubiquitous Language uyumlu
    /// Kategorileri yönetmek için domain odaklý operasyonlar
    /// </summary>
    public interface ICategoryManagementService
    {
        // Kategori Listeleme
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<IEnumerable<CategoryDto>> GetActiveCategoriesAsync();
        Task<IEnumerable<CategoryDto>> GetActiveCategoriesWithSubCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto?> GetCategoryBySlugAsync(string slug);

        // Kategori CRUD Operasyonlarý
        Task<int> CreateCategoryAsync(CategoryDto categoryDto);
        Task<bool> UpdateCategoryAsync(CategoryDto categoryDto);
        Task<bool> DeleteCategoryAsync(int id);

        // Kategori Durumu Yönetimi
        Task<bool> ActivateCategoryAsync(int id);
        Task<bool> DeactivateCategoryAsync(int id);

        // Kategori Sýralama
        Task<bool> ReorderCategoriesAsync(Dictionary<int, int> categoryOrders);

        // Doðrulama
        Task<bool> IsCategoryNameUniqueAsync(string name, int? excludeId = null);
        Task<bool> IsCategorySlugUniqueAsync(string slug, int? excludeId = null);
    }
}
