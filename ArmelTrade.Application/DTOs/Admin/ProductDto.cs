using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.DTOs.Admin
{
    /// <summary>
    /// Ürün Yönetimi için DTO
    /// </summary>
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adý zorunludur")]
        [StringLength(300, ErrorMessage = "Ürün adý en fazla 300 karakter olabilir")]
        [Display(Name = "Ürün Adý")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kýsa açýklama zorunludur")]
        [StringLength(500, ErrorMessage = "Kýsa açýklama en fazla 500 karakter olabilir")]
        [Display(Name = "Kýsa Açýklama")]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Detaylý açýklama zorunludur")]
        [Display(Name = "Detaylý Açýklama")]
        public string Description { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Ürün kodu en fazla 50 karakter olabilir")]
        [Display(Name = "Ürün Kodu (SKU)")]
        public string? ProductCode { get; set; }

        [Display(Name = "Sýralama")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Öne Çýkan Ürün")]
        public bool IsFeatured { get; set; }

        [Required(ErrorMessage = "Kategori seçilmelidir")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Alt Kategori")]
        public int? SubCategoryId { get; set; }

        // Listeleme için
        public string? CategoryName { get; set; }
        public string? SubCategoryName { get; set; }

        // Görsel sayýsý
        public int ImageCount { get; set; }

        // Ana görsel yolu
        public string? PrimaryImagePath { get; set; }
    }
}
