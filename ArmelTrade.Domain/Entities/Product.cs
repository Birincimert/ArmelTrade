using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ArmelTrade.Domain.Entities
{
    // Ürün Ana Nesnesi
    public class Product
    {
        public int Id { get; set; }

        // Ürünün görünen adı
        public string Name { get; set; } = string.Empty;

        // Ürünün kısa tanıtım metni
        public string ShortDescription { get; set; } = string.Empty;

        // Detaylı açıklama
        public string Description { get; set; } = string.Empty;

        // Ürün Kodu (SKU - Stock Keeping Unit)
        public string? ProductCode { get; set; }

        // Sıralama Önceliği
        public int DisplayOrder { get; set; }

        // Aktif/Pasif Durumu
        public bool IsActive { get; set; } = true;

        // Öne çıkan ürün mü?
        public bool IsFeatured { get; set; }

        // Kategori bağlantısı (Foreign Key)
        public int CategoryId { get; set; }

        // Alt Kategori bağlantısı (Foreign Key - Opsiyonel)
        public int? SubCategoryId { get; set; }

        // Navigation properties - EF Core will set these
        public Category Category { get; set; } = null!;

        // Navigasyon Özelliği: Alt Kategori nesnesine erişim
        public SubCategory? SubCategory { get; set; }

        // Görsellerin listesi
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    }
}