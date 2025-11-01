using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Repositories
{
    /// <summary>
    /// Ürün Görseli Repository - Domain odaklý veri eriþim sözleþmesi
    /// </summary>
    public interface IProductImageRepository
    {
        // Temel CRUD
        Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);
        Task<ProductImage?> GetByIdAsync(int id);
        Task<ProductImage?> GetPrimaryByProductIdAsync(int productId);
        Task<int> AddAsync(ProductImage productImage);
        Task<bool> UpdateAsync(ProductImage productImage);
        Task<bool> DeleteAsync(int id);

        // Sorgu Ýþlemleri
        Task<bool> ExistsAsync(int id);
        Task<int> GetCountByProductIdAsync(int productId);
        Task<bool> UnsetAllPrimaryImagesForProductAsync(int productId);
    }
}
