using ArmelTrade.Application.DTOs.Admin;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Alt Kategori Yönetim Servisi - Ubiquitous Language uyumlu
    /// Alt kategorileri yönetmek için domain odaklý operasyonlar
    /// </summary>
    public interface ISubCategoryManagementService
    {
        // Alt Kategori Listeleme
        Task<IEnumerable<SubCategoryDto>> GetAllSubCategoriesAsync();
        Task<IEnumerable<SubCategoryDto>> GetSubCategoriesByCategoryIdAsync(int categoryId);
        Task<IEnumerable<SubCategoryDto>> GetActiveSubCategoriesAsync();
        Task<SubCategoryDto?> GetSubCategoryByIdAsync(int id);
        Task<SubCategoryDto?> GetSubCategoryBySlugAsync(string slug);

        // Alt Kategori CRUD Operasyonlarý
        Task<int> CreateSubCategoryAsync(SubCategoryDto subCategoryDto);
        Task<bool> UpdateSubCategoryAsync(SubCategoryDto subCategoryDto);
        Task<bool> DeleteSubCategoryAsync(int id);

        // Alt Kategori Durumu Yönetimi
        Task<bool> ActivateSubCategoryAsync(int id);
        Task<bool> DeactivateSubCategoryAsync(int id);

        // Alt Kategori Sýralama
        Task<bool> ReorderSubCategoriesAsync(Dictionary<int, int> subCategoryOrders);

        // Doðrulama
        Task<bool> IsSubCategoryNameUniqueInCategoryAsync(string name, int categoryId, int? excludeId = null);
        Task<bool> IsSubCategorySlugUniqueAsync(string slug, int? excludeId = null);
    }
}
