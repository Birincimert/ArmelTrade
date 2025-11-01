using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.DTOs.Admin
{
    /// <summary>
    /// Ürün Görseli Yönetimi için DTO
    /// </summary>
    public class ProductImageDto
    {
        public int Id { get; set; }

        [Display(Name = "Görsel")]
        public string FilePath { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alt metin zorunludur")]
        [StringLength(200, ErrorMessage = "Alt metin en fazla 200 karakter olabilir")]
        [Display(Name = "Alt Metin (SEO)")]
        public string AltText { get; set; } = string.Empty;

        [Display(Name = "Sýralama")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Ana Görsel")]
        public bool IsPrimary { get; set; }

        [Display(Name = "Ürün")]
        public int ProductId { get; set; }

        // Dosya yükleme için
        [Display(Name = "Görsel Dosyasý")]
        public IFormFile? ImageFile { get; set; }
    }
}
