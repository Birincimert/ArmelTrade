using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Ürün Yönetim Servisi Implementasyonu
    /// DDD Best Practices - Domain Logic ve Business Rules bu katmanda
    /// </summary>
    public class ProductManagementService : IProductManagementService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly IProductImageRepository _productImageRepository;

        public ProductManagementService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            ISubCategoryRepository subCategoryRepository,
            IProductImageRepository productImageRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _subCategoryRepository = subCategoryRepository;
            _productImageRepository = productImageRepository;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return await Task.WhenAll(products.Select(async p => await MapToDtoAsync(p)));
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryIdAsync(int categoryId)
        {
            var products = await _productRepository.GetByCategoryIdAsync(categoryId);
            return await Task.WhenAll(products.Select(async p => await MapToDtoAsync(p)));
        }

        public async Task<IEnumerable<ProductDto>> GetProductsBySubCategoryIdAsync(int subCategoryId)
        {
            var products = await _productRepository.GetBySubCategoryIdAsync(subCategoryId);
            return await Task.WhenAll(products.Select(async p => await MapToDtoAsync(p)));
        }

        public async Task<IEnumerable<ProductDto>> GetActiveProductsAsync()
        {
            var products = await _productRepository.GetActiveAsync();
            return await Task.WhenAll(products.Select(async p => await MapToDtoAsync(p)));
        }

        public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync()
        {
            var products = await _productRepository.GetFeaturedAsync();
            return await Task.WhenAll(products.Select(async p => await MapToDtoAsync(p)));
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdWithDetailsAsync(id);
            return product == null ? null : await MapToDtoAsync(product);
        }

        public async Task<int> CreateProductAsync(ProductDto productDto)
        {
            // Business Rule: Kategori mevcut olmalý
            if (!await _categoryRepository.ExistsAsync(productDto.CategoryId))
                throw new InvalidOperationException("Geçersiz kategori ID.");

            // Business Rule: Alt kategori seçildiyse mevcut olmalý ve doðru kategoriye ait olmalý
            if (productDto.SubCategoryId.HasValue)
            {
                var subCategory = await _subCategoryRepository.GetByIdAsync(productDto.SubCategoryId.Value);
                if (subCategory == null)
                    throw new InvalidOperationException("Geçersiz alt kategori ID.");
                
                if (subCategory.CategoryId != productDto.CategoryId)
                    throw new InvalidOperationException("Alt kategori seçilen kategoriye ait deðil.");
            }

            // Business Rule: Ürün kodu varsa benzersiz olmalý
            if (!string.IsNullOrWhiteSpace(productDto.ProductCode))
            {
                if (await _productRepository.ProductCodeExistsAsync(productDto.ProductCode))
                    throw new InvalidOperationException($"'{productDto.ProductCode}' ürün kodu zaten kullanýlýyor.");
            }

            var product = new Product
            {
                Name = productDto.Name,
                ShortDescription = productDto.ShortDescription,
                Description = productDto.Description,
                ProductCode = productDto.ProductCode,
                DisplayOrder = productDto.DisplayOrder,
                IsActive = productDto.IsActive,
                IsFeatured = productDto.IsFeatured,
                CategoryId = productDto.CategoryId,
                SubCategoryId = productDto.SubCategoryId
            };

            return await _productRepository.AddAsync(product);
        }

        public async Task<bool> UpdateProductAsync(ProductDto productDto)
        {
            var product = await _productRepository.GetByIdAsync(productDto.Id);
            if (product == null)
                return false;

            // Business Rule: Kategori mevcut olmalý
            if (!await _categoryRepository.ExistsAsync(productDto.CategoryId))
                throw new InvalidOperationException("Geçersiz kategori ID.");

            // Business Rule: Alt kategori seçildiyse mevcut olmalý ve doðru kategoriye ait olmalý
            if (productDto.SubCategoryId.HasValue)
            {
                var subCategory = await _subCategoryRepository.GetByIdAsync(productDto.SubCategoryId.Value);
                if (subCategory == null)
                    throw new InvalidOperationException("Geçersiz alt kategori ID.");
                
                if (subCategory.CategoryId != productDto.CategoryId)
                    throw new InvalidOperationException("Alt kategori seçilen kategoriye ait deðil.");
            }

            // Business Rule: Ürün kodu varsa benzersiz olmalý (kendisi hariç)
            if (!string.IsNullOrWhiteSpace(productDto.ProductCode))
            {
                if (await _productRepository.ProductCodeExistsAsync(productDto.ProductCode, productDto.Id))
                    throw new InvalidOperationException($"'{productDto.ProductCode}' ürün kodu zaten kullanýlýyor.");
            }

            product.Name = productDto.Name;
            product.ShortDescription = productDto.ShortDescription;
            product.Description = productDto.Description;
            product.ProductCode = productDto.ProductCode;
            product.DisplayOrder = productDto.DisplayOrder;
            product.IsActive = productDto.IsActive;
            product.IsFeatured = productDto.IsFeatured;
            product.CategoryId = productDto.CategoryId;
            product.SubCategoryId = productDto.SubCategoryId;

            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            // Görseller cascade delete ile otomatik silinecek
            return await _productRepository.DeleteAsync(id);
        }

        public async Task<bool> ActivateProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            product.IsActive = true;
            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> DeactivateProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            product.IsActive = false;
            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> MarkProductAsFeaturedAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            product.IsFeatured = true;
            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> UnmarkProductAsFeaturedAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return false;

            product.IsFeatured = false;
            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> ReorderProductsAsync(Dictionary<int, int> productOrders)
        {
            foreach (var order in productOrders)
            {
                var product = await _productRepository.GetByIdAsync(order.Key);
                if (product != null)
                {
                    product.DisplayOrder = order.Value;
                    await _productRepository.UpdateAsync(product);
                }
            }
            return true;
        }

        public async Task<bool> IsProductCodeUniqueAsync(string? productCode, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(productCode))
                return await Task.FromResult(true);

            return !await _productRepository.ProductCodeExistsAsync(productCode, excludeId);
        }

        // Helper Methods
        private Task<ProductDto> MapToDtoAsync(Product product)
        {
            var primaryImage = product.Images?.FirstOrDefault(i => i.IsPrimary);

            var dto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                ShortDescription = product.ShortDescription,
                Description = product.Description,
                ProductCode = product.ProductCode,
                DisplayOrder = product.DisplayOrder,
                IsActive = product.IsActive,
                IsFeatured = product.IsFeatured,
                CategoryId = product.CategoryId,
                SubCategoryId = product.SubCategoryId,
                CategoryName = product.Category?.Name,
                SubCategoryName = product.SubCategory?.Name,
                ImageCount = product.Images?.Count ?? 0,
                PrimaryImagePath = primaryImage?.FilePath
            };

            return Task.FromResult(dto);
        }
    }
}
