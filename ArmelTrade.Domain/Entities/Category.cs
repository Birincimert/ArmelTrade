using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ArmelTrade.Domain.Entities
{
    // Kategori Ana Nesnesi (Örn: Sürgü Sistemleri)
    public class Category
    {
        public int Id { get; set; }

        // Kategori Adı
        public string Name { get; set; } = string.Empty;

        // URL Dostu İsim (Örn: surgu-sistemleri)
        public string Slug { get; set; } = string.Empty;

        // Açıklama
        public string? Description { get; set; }

        // Sıralama Önceliği
        public int DisplayOrder { get; set; }

        // Aktif/Pasif Durumu
        public bool IsActive { get; set; } = true;

        // Navigasyon Özelliği: Bu kategoriye ait alt kategoriler
        public ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();

        // Navigasyon Özelliği: Bu kategoriye ait ürünler
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
