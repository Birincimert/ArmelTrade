using System.ComponentModel.DataAnnotations;

namespace ArmelTrade.Application.DTOs.Admin
{
    /// <summary>
    /// Kategori Yönetimi için DTO
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adý zorunludur")]
        [StringLength(200, ErrorMessage = "Kategori adý en fazla 200 karakter olabilir")]
        [Display(Name = "Kategori Adý")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "URL dostu isim zorunludur")]
        [StringLength(200, ErrorMessage = "URL dostu isim en fazla 200 karakter olabilir")]
        [Display(Name = "URL Dostu Ýsim")]
        [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Sadece küçük harf, rakam ve tire kullanýlabilir")]
        public string Slug { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Açýklama en fazla 1000 karakter olabilir")]
        [Display(Name = "Açýklama")]
        public string? Description { get; set; }

        [Display(Name = "Sýralama")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;

        // Alt kategorilerin sayýsý (listeleme için)
        public int SubCategoryCount { get; set; }

        // Ürün sayýsý (listeleme için)
        public int ProductCount { get; set; }

        // Alt kategoriler (navigation için)
        public ICollection<SubCategoryDto>? SubCategories { get; set; }
    }
}
