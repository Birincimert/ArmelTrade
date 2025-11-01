using ArmelTrade.Application.DTOs.Admin;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Ürün Görseli Yönetim Servisi - Ubiquitous Language uyumlu
    /// Ürün görsellerini yönetmek için domain odaklý operasyonlar
    /// </summary>
    public interface IProductImageManagementService
    {
        // Görsel Listeleme
        Task<IEnumerable<ProductImageDto>> GetImagesByProductIdAsync(int productId);
        Task<ProductImageDto?> GetImageByIdAsync(int id);
        Task<ProductImageDto?> GetPrimaryImageByProductIdAsync(int productId);

        // Görsel CRUD Operasyonlarý - DDD: fileName Controller'dan gelir (Infrastructure Concern)
        Task<int> UploadProductImageAsync(int productId, string fileName, string altText, bool isPrimary = false);
        Task<bool> UpdateImageDetailsAsync(ProductImageDto imageDto);
        Task<bool> DeleteImageAsync(int id);

        // Görsel Yönetimi
        Task<bool> SetAsPrimaryImageAsync(int imageId, int productId);
        Task<bool> ReorderImagesAsync(Dictionary<int, int> imageOrders);

        // Dosya Ýþlemleri
        Task<string> SaveImageFileAsync(IFormFile file);
        Task<bool> DeleteImageFileAsync(string filePath);
    }
}
