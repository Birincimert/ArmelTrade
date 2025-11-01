using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Ürün Görseli Yönetim Servisi Implementasyonu
    /// DDD Best Practices - Domain Logic ve Business Rules bu katmanda
    /// </summary>
    public class ProductImageManagementService : IProductImageManagementService
    {
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;

        public ProductImageManagementService(
            IProductImageRepository productImageRepository,
            IProductRepository productRepository)
        {
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<ProductImageDto>> GetImagesByProductIdAsync(int productId)
        {
            var images = await _productImageRepository.GetByProductIdAsync(productId);
            return images.Select(MapToDto);
        }

        public async Task<ProductImageDto?> GetImageByIdAsync(int id)
        {
            var image = await _productImageRepository.GetByIdAsync(id);
            return image == null ? null : MapToDto(image);
        }

        public async Task<ProductImageDto?> GetPrimaryImageByProductIdAsync(int productId)
        {
            var image = await _productImageRepository.GetPrimaryByProductIdAsync(productId);
            return image == null ? null : MapToDto(image);
        }

        public async Task<int> UploadProductImageAsync(int productId, string fileName, string altText, bool isPrimary = false)
        {
            // Business Rule: Ürün mevcut olmalý
            if (!await _productRepository.ExistsAsync(productId))
                throw new InvalidOperationException("Geçersiz ürün ID.");

            // Business Rule: FileName boþ olmamalý
            if (string.IsNullOrWhiteSpace(fileName))
                throw new InvalidOperationException("Dosya adý geçersiz.");

            // Controller'dan gelen fileName ile path oluþtur
            var filePath = $"/uploads/products/{fileName}";

            // Eðer bu görsel primary olarak iþaretlendiyse, diðerlerini kaldýr
            if (isPrimary)
            {
                await _productImageRepository.UnsetAllPrimaryImagesForProductAsync(productId);
            }

            // Yeni görsel kaydýný oluþtur
            var productImage = new ProductImage
            {
                FilePath = filePath,
                AltText = altText,
                DisplayOrder = await _productImageRepository.GetCountByProductIdAsync(productId),
                IsPrimary = isPrimary,
                ProductId = productId
            };

            return await _productImageRepository.AddAsync(productImage);
        }

        public async Task<bool> UpdateImageDetailsAsync(ProductImageDto imageDto)
        {
            var image = await _productImageRepository.GetByIdAsync(imageDto.Id);
            if (image == null)
                return false;

            image.AltText = imageDto.AltText;
            image.DisplayOrder = imageDto.DisplayOrder;

            // Primary durumu deðiþiyorsa
            if (imageDto.IsPrimary && !image.IsPrimary)
            {
                await _productImageRepository.UnsetAllPrimaryImagesForProductAsync(image.ProductId);
                image.IsPrimary = true;
            }
            else if (!imageDto.IsPrimary && image.IsPrimary)
            {
                image.IsPrimary = false;
            }

            return await _productImageRepository.UpdateAsync(image);
        }

        public async Task<bool> DeleteImageAsync(int id)
        {
            var image = await _productImageRepository.GetByIdAsync(id);
            if (image == null)
                return false;

            // Fiziksel dosya silme iþlemi Controller'da yapýlacak
            // Veritabanýndan sil
            return await _productImageRepository.DeleteAsync(id);
        }

        public async Task<bool> SetAsPrimaryImageAsync(int imageId, int productId)
        {
            var image = await _productImageRepository.GetByIdAsync(imageId);
            if (image == null || image.ProductId != productId)
                return false;

            // Önce tüm primary iþaretlerini kaldýr
            await _productImageRepository.UnsetAllPrimaryImagesForProductAsync(productId);

            // Bu görseli primary yap
            image.IsPrimary = true;
            return await _productImageRepository.UpdateAsync(image);
        }

        public async Task<bool> ReorderImagesAsync(Dictionary<int, int> imageOrders)
        {
            foreach (var order in imageOrders)
            {
                var image = await _productImageRepository.GetByIdAsync(order.Key);
                if (image != null)
                {
                    image.DisplayOrder = order.Value;
                    await _productImageRepository.UpdateAsync(image);
                }
            }
            return true;
        }

        /// <summary>
        /// Görsel dosya yolu oluþturur (Fiziksel kaydetme Controller'da yapýlýr)
        /// DDD Best Practice: Infrastructure Details (File System) Domain'den ayrýlmýþtýr
        /// </summary>
        public async Task<string> SaveImageFileAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = $"/uploads/products/{fileName}";
            return await Task.FromResult(filePath);
        }

        public async Task<bool> DeleteImageFileAsync(string filePath)
        {
            // Bu metot Controller'dan çaðrýlacak
            return await Task.FromResult(true);
        }

        // Helper Methods
        private static ProductImageDto MapToDto(ProductImage image)
        {
            return new ProductImageDto
            {
                Id = image.Id,
                FilePath = image.FilePath,
                AltText = image.AltText,
                DisplayOrder = image.DisplayOrder,
                IsPrimary = image.IsPrimary,
                ProductId = image.ProductId
            };
        }
    }
}
