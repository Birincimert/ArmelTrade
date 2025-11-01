using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.DTOs
{
    // YENİ ÜRÜN OLUŞTURMA İÇİN DTO (ID Almaz!)
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kısa açıklama zorunludur.")]
        [MaxLength(500)]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Detaylı açıklama zorunludur.")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori seçimi zorunludur.")]
        public int CategoryId { get; set; }

        // Yeni ürün eklenirken görseller zorunlu olabilir
        [Display(Name = "Ürün Görselleri")]
        [Required(ErrorMessage = "En az bir görsel yüklenmelidir.")]
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
    }
}