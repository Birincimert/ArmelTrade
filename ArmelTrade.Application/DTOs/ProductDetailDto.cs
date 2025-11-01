using System.Collections.Generic;

namespace ArmelTrade.Application.DTOs
{
    /// <summary>
    /// Ürün Detay Sayfasý için DTO
    /// DDD: Bu DTO, Public Bounded Context'te müþterilere ürün detaylarýný göstermek için kullanýlýr
    /// </summary>
    public class ProductDetailDto
    {
        public int Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        public string ShortDescription { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        public string? ProductCode { get; set; }
        
        public string? SKU { get; set; }
        
        public bool IsFeatured { get; set; }
        
        // Kategori Bilgileri
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public CategoryDto? Category { get; set; }
        
        // Alt Kategori Bilgileri (Opsiyonel)
        public int? SubCategoryId { get; set; }
        public string? SubCategoryName { get; set; }
        public SubCategoryDto? SubCategory { get; set; }
        
        // Ürün Görselleri
        public string? MainImagePath { get; set; }
        public List<ProductImageInfo> Images { get; set; } = new List<ProductImageInfo>();
    }
    
    /// <summary>
    /// Ürün Görsel Bilgisi
    /// </summary>
    public class ProductImageInfo
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsMainImage { get; set; }
        public int DisplayOrder { get; set; }
    }

    /// <summary>
    /// Kategori Özet Bilgisi
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
    }

    /// <summary>
    /// Alt Kategori Özet Bilgisi
    /// </summary>
    public class SubCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }
}
