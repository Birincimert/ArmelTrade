using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ArmelTrade.Application.DTOs
{
    // MEVCUT ÜRÜNÜ GÜNCELLEME İÇİN DTO (ID ZORUNLUDUR!)
    public class ProductUpdateDto
    {
        // Güncellenecek ürünü tanımlamak için zorunlu ID
        [Required]
        public int Id { get; set; }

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

        // Güncelleme sırasında görseller zorunlu olmayabilir.
        [Display(Name = "Yeni Görseller (İsteğe Bağlı)")]
        public List<IFormFile>? NewImages { get; set; }
    }
}