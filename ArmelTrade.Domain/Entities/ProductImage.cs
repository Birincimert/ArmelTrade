using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmelTrade.Domain.Entities
{
    // Ürün Görseli Nesnesi
    public class ProductImage
    {
        public int Id { get; set; }

        // Görselin dosya yolu (wwwroot'taki)
        public string FilePath { get; set; }

        // SEO ve Erişilebilirlik için Alt Metni
        public string AltText { get; set; }

        // Sıralama Önceliği (Hangi görsel önce gösterilecek)
        public int DisplayOrder { get; set; }

        // Ana görsel mi?
        public bool IsPrimary { get; set; }

        // Ürün bağlantısı (Foreign Key)
        public int ProductId { get; set; }

        // Navigasyon Özelliği: Hangi ürüne ait olduğunu gösterir
        public Product Product { get; set; }
    }
}