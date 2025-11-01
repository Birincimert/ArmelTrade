using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

// Bu DTO, Admin panelinde (CRUD) ürün ekleme ve düzenleme formları için kullanılır.
namespace ArmelTrade.Application.DTOs
{
    // Bu DTO, Anasayfa veya Ürün Listeleme View'leri için kullanılır.
    public class ProductListDto
    {
        // 1. Ürünün benzersiz ID'si
        public int Id { get; set; }

        // 2. Ürünün Adı
        public string Name { get; set; } = string.Empty; // CS8618 uyarısını engellemek için = string.Empty; ekleyebiliriz.

        // 3. Ürünün listelenirken görünen kısa açıklaması
        public string ShortDescription { get; set; } = string.Empty;

        // 4. Listenin ana görsel yolu (Entity'deki ProductImage koleksiyonundan alınacak)
        public string PrimaryImagePath { get; set; } = string.Empty;

        // 5. Ait olduğu Kategori Adı (Entity'deki Category nesnesinden alınacak)
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        // ✅ SORUN 4 ÇÖZÜMÜ: Ürün Kodu ve Öne Çıkan özellikleri ekle
        public string? ProductCode { get; set; }

        public bool IsFeatured { get; set; }
    }
}