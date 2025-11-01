using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Kategori Yönetim Servisi Implementasyonu
    /// DDD Best Practices - Domain Logic ve Business Rules bu katmanda
    /// </summary>
    public class CategoryManagementService : ICategoryManagementService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ISubCategoryRepository _subCategoryRepository;

        public CategoryManagementService(
            ICategoryRepository categoryRepository, 
            ISubCategoryRepository subCategoryRepository)
        {
            _categoryRepository = categoryRepository;
            _subCategoryRepository = subCategoryRepository;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryDtos = new List<CategoryDto>();

            foreach (var category in categories)
            {
                var dto = MapToDto(category);
                // Dinamik sayýlarý doldur
                dto.SubCategoryCount = await _categoryRepository.GetSubCategoryCountAsync(category.Id);
                dto.ProductCount = await _categoryRepository.GetProductCountAsync(category.Id);
                categoryDtos.Add(dto);
            }

            return categoryDtos;
        }

        public async Task<IEnumerable<CategoryDto>> GetActiveCategoriesAsync()
        {
            var categories = await _categoryRepository.GetActiveAsync();
            return categories.Select(MapToDto);
        }

        /// <summary>
        /// Alt kategoriler ile birlikte aktif kategorileri getirir
        /// DDD: Navigation için gerekli aggregate data
        /// </summary>
        public async Task<IEnumerable<CategoryDto>> GetActiveCategoriesWithSubCategoriesAsync()
        {
            var categories = await _categoryRepository.GetActiveAsync();
            var categoryDtos = new List<CategoryDto>();

            foreach (var category in categories.OrderBy(c => c.DisplayOrder))
            {
                var dto = MapToDto(category);
                
                // Alt kategorileri getir
                var subCategories = await _subCategoryRepository.GetActiveByCategoryIdAsync(category.Id);
                dto.SubCategories = subCategories.Select(sc => new SubCategoryDto
                {
                    Id = sc.Id,
                    Name = sc.Name,
                    Slug = sc.Slug,
                    CategoryId = sc.CategoryId,
                    DisplayOrder = sc.DisplayOrder,
                    IsActive = sc.IsActive
                }).ToList();

                categoryDtos.Add(dto);
            }

            return categoryDtos;
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return null;

            var dto = MapToDto(category);
            dto.SubCategoryCount = await _categoryRepository.GetSubCategoryCountAsync(id);
            dto.ProductCount = await _categoryRepository.GetProductCountAsync(id);
            
            return dto;
        }

        public async Task<CategoryDto?> GetCategoryBySlugAsync(string slug)
        {
            var category = await _categoryRepository.GetBySlugAsync(slug);
            return category == null ? null : MapToDto(category);
        }

        public async Task<int> CreateCategoryAsync(CategoryDto categoryDto)
        {
            // Business Rule: Ýsim benzersiz olmalý
            if (await _categoryRepository.NameExistsAsync(categoryDto.Name))
                throw new InvalidOperationException($"'{categoryDto.Name}' adýnda bir kategori zaten mevcut.");

            // Business Rule: Slug benzersiz olmalý
            if (await _categoryRepository.SlugExistsAsync(categoryDto.Slug))
                throw new InvalidOperationException($"'{categoryDto.Slug}' slug'ý zaten kullanýlýyor.");

            var category = new Category
            {
                Name = categoryDto.Name,
                Slug = categoryDto.Slug,
                Description = categoryDto.Description,
                DisplayOrder = categoryDto.DisplayOrder,
                IsActive = categoryDto.IsActive
            };

            return await _categoryRepository.AddAsync(category);
        }

        public async Task<bool> UpdateCategoryAsync(CategoryDto categoryDto)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryDto.Id);
            if (category == null)
                return false;

            // Business Rule: Ýsim benzersiz olmalý (kendisi hariç)
            if (await _categoryRepository.NameExistsAsync(categoryDto.Name, categoryDto.Id))
                throw new InvalidOperationException($"'{categoryDto.Name}' adýnda bir kategori zaten mevcut.");

            // Business Rule: Slug benzersiz olmalý (kendisi hariç)
            if (await _categoryRepository.SlugExistsAsync(categoryDto.Slug, categoryDto.Id))
                throw new InvalidOperationException($"'{categoryDto.Slug}' slug'ý zaten kullanýlýyor.");

            category.Name = categoryDto.Name;
            category.Slug = categoryDto.Slug;
            category.Description = categoryDto.Description;
            category.DisplayOrder = categoryDto.DisplayOrder;
            category.IsActive = categoryDto.IsActive;

            return await _categoryRepository.UpdateAsync(category);
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            // Business Rule: Alt kategorisi veya ürünü olan kategori silinemez
            var subCategoryCount = await _categoryRepository.GetSubCategoryCountAsync(id);
            if (subCategoryCount > 0)
                throw new InvalidOperationException("Alt kategorisi olan kategori silinemez. Önce alt kategorileri silin.");

            var productCount = await _categoryRepository.GetProductCountAsync(id);
            if (productCount > 0)
                throw new InvalidOperationException("Ürünü olan kategori silinemez. Önce ürünleri silin veya baþka kategoriye taþýyýn.");

            return await _categoryRepository.DeleteAsync(id);
        }

        public async Task<bool> ActivateCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return false;

            category.IsActive = true;
            return await _categoryRepository.UpdateAsync(category);
        }

        public async Task<bool> DeactivateCategoryAsync(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return false;

            category.IsActive = false;
            return await _categoryRepository.UpdateAsync(category);
        }

        public async Task<bool> ReorderCategoriesAsync(Dictionary<int, int> categoryOrders)
        {
            foreach (var order in categoryOrders)
            {
                var category = await _categoryRepository.GetByIdAsync(order.Key);
                if (category != null)
                {
                    category.DisplayOrder = order.Value;
                    await _categoryRepository.UpdateAsync(category);
                }
            }
            return true;
        }

        public async Task<bool> IsCategoryNameUniqueAsync(string name, int? excludeId = null)
        {
            return !await _categoryRepository.NameExistsAsync(name, excludeId);
        }

        public async Task<bool> IsCategorySlugUniqueAsync(string slug, int? excludeId = null)
        {
            return !await _categoryRepository.SlugExistsAsync(slug, excludeId);
        }

        // Helper Methods
        private static CategoryDto MapToDto(Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Slug = category.Slug,
                Description = category.Description,
                DisplayOrder = category.DisplayOrder,
                IsActive = category.IsActive,
                SubCategoryCount = 0, // Ayrý olarak doldurulacak
                ProductCount = 0 // Ayrý olarak doldurulacak
            };
        }
    }
}
