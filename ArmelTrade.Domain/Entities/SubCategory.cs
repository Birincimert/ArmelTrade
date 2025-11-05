using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmelTrade.Domain.Entities
{
    /// <summary>
    /// Alt Kategori (SubCategory) - Kategorilerin alt gruplarý
    /// Örnek: Sürgü Sistemleri > Yumuþak Kapanýr Sürgüler
    /// </summary>
    public class SubCategory
    {
        public int Id { get; set; }

        // Alt Kategori Adý
        public string Name { get; set; } = string.Empty;

        // URL Dostu Ýsim
        public string Slug { get; set; } = string.Empty;

        // Açýklama
        public string? Description { get; set; }

        // Sýralama Önceliði
        public int DisplayOrder { get; set; }

        // Aktif/Pasif Durumu
        public bool IsActive { get; set; } = true;

        // Üst Kategori baðlantýsý (Foreign Key)
        public int CategoryId { get; set; }

        // Navigasyon Özelliði: Üst Kategori
        public Category Category { get; set; } = null!;

        // Navigasyon Özelliði: Bu alt kategoriye ait ürünler
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
