using System.ComponentModel.DataAnnotations;

namespace ArmelTrade.Application.DTOs.Admin
{
    /// <summary>
    /// Alt Kategori Yönetimi için DTO
    /// </summary>
    public class SubCategoryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Alt kategori adý zorunludur")]
        [StringLength(200, ErrorMessage = "Alt kategori adý en fazla 200 karakter olabilir")]
        [Display(Name = "Alt Kategori Adý")]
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

        [Required(ErrorMessage = "Üst kategori seçilmelidir")]
        [Display(Name = "Üst Kategori")]
        public int CategoryId { get; set; }

        // Listeleme için
        public string? CategoryName { get; set; }

        // Ürün sayýsý (listeleme için)
        public int ProductCount { get; set; }
    }
}
