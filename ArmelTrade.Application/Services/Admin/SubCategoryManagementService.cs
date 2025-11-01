using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Alt Kategori Yönetim Servisi Implementasyonu
    /// DDD Best Practices - Domain Logic ve Business Rules bu katmanda
    /// </summary>
    public class SubCategoryManagementService : ISubCategoryManagementService
    {
        private readonly ISubCategoryRepository _subCategoryRepository;
        private readonly ICategoryRepository _categoryRepository;

        public SubCategoryManagementService(
            ISubCategoryRepository subCategoryRepository,
            ICategoryRepository categoryRepository)
        {
            _subCategoryRepository = subCategoryRepository;
            _categoryRepository = categoryRepository;
        }

        /// <summary>
        /// Tüm alt kategorileri getir (Ürün sayýlarýyla birlikte)
        /// </summary>
        public async Task<IEnumerable<SubCategoryDto>> GetAllSubCategoriesAsync()
        {
            var subCategories = await _subCategoryRepository.GetAllAsync();
            var subCategoryDtos = new List<SubCategoryDto>();

            foreach (var subCategory in subCategories)
            {
                var dto = MapToDto(subCategory);
                // ? SORUN 2 ÇÖZÜMÜ: Dinamik ürün sayýsýný doldur
                dto.ProductCount = await _subCategoryRepository.GetProductCountAsync(subCategory.Id);
                subCategoryDtos.Add(dto);
            }

            return subCategoryDtos;
        }

        /// <summary>
        /// Kategoriye göre alt kategorileri getir (Ürün sayýlarýyla birlikte)
        /// </summary>
        public async Task<IEnumerable<SubCategoryDto>> GetSubCategoriesByCategoryIdAsync(int categoryId)
        {
            var subCategories = await _subCategoryRepository.GetByCategoryIdAsync(categoryId);
            var subCategoryDtos = new List<SubCategoryDto>();

            foreach (var subCategory in subCategories)
            {
                var dto = MapToDto(subCategory);
                // ? SORUN 2 ÇÖZÜMÜ: Dinamik ürün sayýsýný doldur
                dto.ProductCount = await _subCategoryRepository.GetProductCountAsync(subCategory.Id);
                subCategoryDtos.Add(dto);
            }

            return subCategoryDtos;
        }

        public async Task<IEnumerable<SubCategoryDto>> GetActiveSubCategoriesAsync()
        {
            var subCategories = await _subCategoryRepository.GetActiveAsync();
            return subCategories.Select(MapToDto);
        }

        public async Task<SubCategoryDto?> GetSubCategoryByIdAsync(int id)
        {
            var subCategory = await _subCategoryRepository.GetByIdAsync(id);
            if (subCategory == null)
                return null;

            var dto = MapToDto(subCategory);
            dto.ProductCount = await _subCategoryRepository.GetProductCountAsync(id);
            
            return dto;
        }

        public async Task<SubCategoryDto?> GetSubCategoryBySlugAsync(string slug)
        {
            var subCategory = await _subCategoryRepository.GetBySlugAsync(slug);
            return subCategory == null ? null : MapToDto(subCategory);
        }

        public async Task<int> CreateSubCategoryAsync(SubCategoryDto subCategoryDto)
        {
            // Business Rule: Üst kategori mevcut olmalý
            if (!await _categoryRepository.ExistsAsync(subCategoryDto.CategoryId))
                throw new InvalidOperationException("Geçersiz kategori ID.");

            // Business Rule: Ýsim ayný kategori içinde benzersiz olmalý
            if (await _subCategoryRepository.NameExistsInCategoryAsync(
                subCategoryDto.Name, subCategoryDto.CategoryId))
                throw new InvalidOperationException(
                    $"Bu kategoride '{subCategoryDto.Name}' adýnda bir alt kategori zaten mevcut.");

            // Business Rule: Slug benzersiz olmalý
            if (await _subCategoryRepository.SlugExistsAsync(subCategoryDto.Slug))
                throw new InvalidOperationException($"'{subCategoryDto.Slug}' slug'ý zaten kullanýlýyor.");

            var subCategory = new SubCategory
            {
                Name = subCategoryDto.Name,
                Slug = subCategoryDto.Slug,
                Description = subCategoryDto.Description,
                DisplayOrder = subCategoryDto.DisplayOrder,
                IsActive = subCategoryDto.IsActive,
                CategoryId = subCategoryDto.CategoryId
            };

            return await _subCategoryRepository.AddAsync(subCategory);
        }

        public async Task<bool> UpdateSubCategoryAsync(SubCategoryDto subCategoryDto)
        {
            var subCategory = await _subCategoryRepository.GetByIdAsync(subCategoryDto.Id);
            if (subCategory == null)
                return false;

            // Business Rule: Üst kategori mevcut olmalý
            if (!await _categoryRepository.ExistsAsync(subCategoryDto.CategoryId))
                throw new InvalidOperationException("Geçersiz kategori ID.");

            // Business Rule: Ýsim ayný kategori içinde benzersiz olmalý (kendisi hariç)
            if (await _subCategoryRepository.NameExistsInCategoryAsync(
                subCategoryDto.Name, subCategoryDto.CategoryId, subCategoryDto.Id))
                throw new InvalidOperationException(
                    $"Bu kategoride '{subCategoryDto.Name}' adýnda bir alt kategori zaten mevcut.");

            // Business Rule: Slug benzersiz olmalý (kendisi hariç)
            if (await _subCategoryRepository.SlugExistsAsync(subCategoryDto.Slug, subCategoryDto.Id))
                throw new InvalidOperationException($"'{subCategoryDto.Slug}' slug'ý zaten kullanýlýyor.");

            subCategory.Name = subCategoryDto.Name;
            subCategory.Slug = subCategoryDto.Slug;
            subCategory.Description = subCategoryDto.Description;
            subCategory.DisplayOrder = subCategoryDto.DisplayOrder;
            subCategory.IsActive = subCategoryDto.IsActive;
            subCategory.CategoryId = subCategoryDto.CategoryId;

            return await _subCategoryRepository.UpdateAsync(subCategory);
        }

        public async Task<bool> DeleteSubCategoryAsync(int id)
        {
            // Business Rule: Ürünü olan alt kategori silinemez
            var productCount = await _subCategoryRepository.GetProductCountAsync(id);
            if (productCount > 0)
                throw new InvalidOperationException(
                    "Ürünü olan alt kategori silinemez. Önce ürünleri silin veya baþka alt kategoriye taþýyýn.");

            return await _subCategoryRepository.DeleteAsync(id);
        }

        public async Task<bool> ActivateSubCategoryAsync(int id)
        {
            var subCategory = await _subCategoryRepository.GetByIdAsync(id);
            if (subCategory == null)
                return false;

            subCategory.IsActive = true;
            return await _subCategoryRepository.UpdateAsync(subCategory);
        }

        public async Task<bool> DeactivateSubCategoryAsync(int id)
        {
            var subCategory = await _subCategoryRepository.GetByIdAsync(id);
            if (subCategory == null)
                return false;

            subCategory.IsActive = false;
            return await _subCategoryRepository.UpdateAsync(subCategory);
        }

        public async Task<bool> ReorderSubCategoriesAsync(Dictionary<int, int> subCategoryOrders)
        {
            foreach (var order in subCategoryOrders)
            {
                var subCategory = await _subCategoryRepository.GetByIdAsync(order.Key);
                if (subCategory != null)
                {
                    subCategory.DisplayOrder = order.Value;
                    await _subCategoryRepository.UpdateAsync(subCategory);
                }
            }
            return true;
        }

        public async Task<bool> IsSubCategoryNameUniqueInCategoryAsync(
            string name, int categoryId, int? excludeId = null)
        {
            return !await _subCategoryRepository.NameExistsInCategoryAsync(name, categoryId, excludeId);
        }

        public async Task<bool> IsSubCategorySlugUniqueAsync(string slug, int? excludeId = null)
        {
            return !await _subCategoryRepository.SlugExistsAsync(slug, excludeId);
        }

        // Helper Methods
        private static SubCategoryDto MapToDto(SubCategory subCategory)
        {
            return new SubCategoryDto
            {
                Id = subCategory.Id,
                Name = subCategory.Name,
                Slug = subCategory.Slug,
                Description = subCategory.Description,
                DisplayOrder = subCategory.DisplayOrder,
                IsActive = subCategory.IsActive,
                CategoryId = subCategory.CategoryId,
                CategoryName = subCategory.Category?.Name,
                ProductCount = 0 // Will be populated separately if needed
            };
        }
    }
}
