using ArmelTrade.Application.DTOs;
using ArmelTrade.Application.Mappers;
using ArmelTrade.Application.Repositories;
using AutoMapper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ArmelTrade.Application.Services
{
    /// <summary>
    /// Public Product Service Implementation
    /// DDD: Public Bounded Context - Müşterilere yönelik ürün servisi
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository repository, 
            ICategoryRepository categoryRepository,
            IMapper mapper)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Öne çıkan ürünleri getir (Anasayfa için)
        /// </summary>
        public async Task<IEnumerable<ProductListDto>> GetFeaturedProductsAsync()
        {
            var products = await _repository.GetFeaturedProductsWithDetailsAsync(8);
            return _mapper.Map<IEnumerable<ProductListDto>>(products);
        }

        /// <summary>
        /// Tüm aktif ürünleri getir
        /// </summary>
        public async Task<IEnumerable<ProductListDto>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllActiveProductsWithDetailsAsync();
            return _mapper.Map<IEnumerable<ProductListDto>>(products);
        }

        /// <summary>
        /// Kategoriye göre ürünleri getir
        /// </summary>
        public async Task<IEnumerable<ProductListDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _repository.GetByCategoryIdAsync(categoryId);
            
            // Sadece aktif ürünleri filtrele
            var activeProducts = products.Where(p => p.IsActive).ToList();
            
            return _mapper.Map<IEnumerable<ProductListDto>>(activeProducts);
        }

        /// <summary>
        /// Alt kategoriye göre ürünleri getir
        /// DDD: SubCategory bazlı ürün filtreleme
        /// </summary>
        public async Task<IEnumerable<ProductListDto>> GetProductsBySubCategoryAsync(int subCategoryId)
        {
            var products = await _repository.GetBySubCategoryIdAsync(subCategoryId);
        
            // Sadece aktif ürünleri filtrele
            var activeProducts = products.Where(p => p.IsActive).ToList();
            
            return _mapper.Map<IEnumerable<ProductListDto>>(activeProducts);
        }

        /// <summary>
        /// Ürün detayını getir (Görsellerle birlikte)
        /// </summary>
        public async Task<ProductDetailDto?> GetProductDetailAsync(int id)
        {
            var product = await _repository.GetByIdWithAllDetailsAsync(id);
            
            if (product == null || !product.IsActive)
                return null;
            
            return _mapper.Map<ProductDetailDto>(product);
        }

        /// <summary>
        /// Tüm kategorileri getir
        /// </summary>
        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        /// <summary>
        /// Ürünleri adına göre ara
        /// DDD: SearchProducts - Ubiquitous Language
        /// </summary>
        public async Task<IEnumerable<ProductListDto>> SearchProductsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 3)
                return Enumerable.Empty<ProductListDto>();

            var products = await _repository.GetAllActiveProductsWithDetailsAsync();
            
            // Adına, kısa açıklamasına veya ürün koduna göre ara (case-insensitive)
            var searchQuery = query.ToLower();
            var searchResults = products.Where(p =>
                p.Name.ToLower().Contains(searchQuery) ||
                p.ShortDescription.ToLower().Contains(searchQuery) ||
                (!string.IsNullOrEmpty(p.ProductCode) && p.ProductCode.ToLower().Contains(searchQuery))
            ).ToList();
            
            return _mapper.Map<IEnumerable<ProductListDto>>(searchResults);
        }

        // Admin için metodlar
        public async Task AddProductAsync(ProductCreateDto productDto)
        {
            var product = _mapper.Map<Domain.Entities.Product>(productDto);
            await _repository.AddAsync(product);
        }

        public async Task<ProductUpdateDto?> GetProductForUpdateAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;
            return _mapper.Map<ProductUpdateDto>(product);
        }
    }
}