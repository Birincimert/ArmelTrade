using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Repositories
{
    /// <summary>
    /// Alt Kategori Repository - Domain odaklý veri eriþim sözleþmesi
    /// </summary>
    public interface ISubCategoryRepository
    {
        // Temel CRUD
        Task<IEnumerable<SubCategory>> GetAllAsync();
        Task<IEnumerable<SubCategory>> GetActiveAsync();
        Task<IEnumerable<SubCategory>> GetByCategoryIdAsync(int categoryId);
        Task<IEnumerable<SubCategory>> GetActiveByCategoryIdAsync(int categoryId);
        Task<SubCategory?> GetByIdAsync(int id);
        Task<SubCategory?> GetBySlugAsync(string slug);
        Task<SubCategory?> GetByIdWithProductsAsync(int id);
        Task<int> AddAsync(SubCategory subCategory);
        Task<bool> UpdateAsync(SubCategory subCategory);
        Task<bool> DeleteAsync(int id);

        // Sorgu Ýþlemleri
        Task<bool> ExistsAsync(int id);
        Task<bool> NameExistsInCategoryAsync(string name, int categoryId, int? excludeId = null);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
        Task<int> GetProductCountAsync(int subCategoryId);
    }
}
