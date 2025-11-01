using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Repositories
{
    /// <summary>
    /// Kategori Repository - Domain odaklý veri eriþim sözleþmesi
    /// </summary>
    public interface ICategoryRepository
    {
        // Temel CRUD
        Task<IEnumerable<Category>> GetAllAsync();
        Task<IEnumerable<Category>> GetActiveAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category?> GetBySlugAsync(string slug);
        Task<Category?> GetByIdWithSubCategoriesAsync(int id);
        Task<Category?> GetByIdWithProductsAsync(int id);
        Task<int> AddAsync(Category category);
        Task<bool> UpdateAsync(Category category);
        Task<bool> DeleteAsync(int id);

        // Sorgu Ýþlemleri
        Task<bool> ExistsAsync(int id);
        Task<bool> NameExistsAsync(string name, int? excludeId = null);
        Task<bool> SlugExistsAsync(string slug, int? excludeId = null);
        Task<int> GetProductCountAsync(int categoryId);
        Task<int> GetSubCategoryCountAsync(int categoryId);
    }
}
