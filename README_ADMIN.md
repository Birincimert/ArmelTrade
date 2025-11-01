# Armel Trade Admin Panel

## ?? Genel Bakýþ

Armel Trade Admin Paneli, Domain-Driven Design (DDD) prensipleri ve Ubiquitous Language yaklaþýmýyla geliþtirilmiþ, 
profesyonel bir e-ticaret yönetim sistemidir.

## ? Özellikler

### Kategori Yönetimi
- ? Kategori oluþturma, düzenleme ve silme
- ? Kategori sýralama (DisplayOrder)
- ? Aktif/Pasif durumu yönetimi
- ? Otomatik URL-dostu slug oluþturma
- ? Kategori baþýna alt kategori ve ürün sayýsý görüntüleme

### Alt Kategori Yönetimi
- ? Kategorilere baðlý alt kategori oluþturma
- ? Alt kategori düzenleme ve silme
- ? Kategori bazlý filtreleme
- ? Aktif/Pasif durumu yönetimi
- ? Benzersiz slug kontrolü

### Ürün Yönetimi
- ? Ürün oluþturma, düzenleme ve silme
- ? Kategori ve alt kategori atama
- ? Ürün kodu (SKU) yönetimi
- ? Öne çýkan ürün iþaretleme
- ? Aktif/Pasif durumu yönetimi
- ? Çoklu görsel yükleme
- ? Ana görsel belirleme
- ? Görsel sýralama

## ?? Baþlangýç

### Admin Paneline Eriþim

```
URL: https://localhost:5001/Admin
veya
URL: https://localhost:5001/Admin/Dashboard
```

### Ýlk Kullaným

1. **Kategoriler Oluþturun**
   - Admin Panel > Kategoriler > Yeni Kategori
   - Kategori adý, açýklama ve sýralama girin
   - Otomatik slug oluþturulacaktýr

2. **Alt Kategoriler Ekleyin** (Opsiyonel)
   - Admin Panel > Alt Kategoriler > Yeni Alt Kategori
   - Üst kategori seçin
   - Alt kategori bilgilerini girin

3. **Ürünleri Ekleyin**
   - Admin Panel > Ürünler > Yeni Ürün
   - Ürün detaylarýný girin
   - Kategori ve alt kategori seçin
   - Ürün görselleri ekleyin

## ??? Mimari

### DDD Katmanlarý

```
ArmelTrade/
??? Domain/                    # Domain Layer (Entity'ler)
?   ??? Entities/
?       ??? Category.cs
?       ??? SubCategory.cs
?       ??? Product.cs
?       ??? ProductImage.cs
?
??? Application/               # Application Layer (Business Logic)
?   ??? DTOs/Admin/
?   ??? Services/Admin/
?   ??? Repositories/
?
??? Infrastructure/            # Infrastructure Layer (Data Access)
?   ??? Data/
?   ??? Repositories/
?   ??? Migrations/
?
??? Web/                       # Presentation Layer
    ??? Areas/Admin/
    ?   ??? Controllers/
    ?   ??? Views/
    ??? wwwroot/
```

### Ubiquitous Language

Projede kullanýlan terimler:

- **Category** (Kategori): Ana ürün sýnýflandýrmasý
- **SubCategory** (Alt Kategori): Kategorilerin alt gruplarý
- **Product** (Ürün): Satýlacak ürün
- **ProductImage** (Ürün Görseli): Ürün görselleri
- **DisplayOrder** (Görüntüleme Sýrasý): Sýralama önceliði
- **IsActive** (Aktif mi?): Görünürlük durumu
- **IsFeatured** (Öne Çýkan mý?): Anasayfada öne çýkarma
- **Slug**: URL-dostu isim

## ??? Teknik Detaylar

### Teknolojiler

- **.NET 8.0**: Framework
- **ASP.NET Core MVC**: Web framework
- **Entity Framework Core**: ORM
- **SQLite**: Veritabaný
- **Bootstrap 5**: UI Framework
- **Font Awesome**: Ýkonlar
- **jQuery**: JavaScript kütüphanesi

### Design Patterns

- ? **Repository Pattern**: Veri eriþim soyutlamasý
- ? **Service Layer Pattern**: Ýþ mantýðý kapsülleme
- ? **DTO Pattern**: Veri transfer nesneleri
- ? **Dependency Injection**: Baðýmlýlýk yönetimi

### SOLID Prensipleri

- **S**ingle Responsibility: Her sýnýf tek bir sorumluluða sahip
- **O**pen/Closed: Geniþletmeye açýk, deðiþikliðe kapalý
- **L**iskov Substitution: Alt sýnýflar üst sýnýf yerine kullanýlabilir
- **I**nterface Segregation: Arayüzler ayrýþtýrýlmýþ
- **D**ependency Inversion: Soyutlamalara baðýmlýlýk

## ?? Kullaným Örnekleri

### Kategori Oluþturma

```csharp
var categoryDto = new CategoryDto
{
    Name = "Sürgü Sistemleri",
    Slug = "surgu-sistemleri",  // Otomatik oluþturulur
    Description = "Yumuþak kapanýr sürgü sistemleri",
    DisplayOrder = 1,
    IsActive = true
};

await _categoryService.CreateCategoryAsync(categoryDto);
```

### Ürün Ekleme

```csharp
var productDto = new ProductDto
{
    Name = "Yumuþak Kapanýr Sürgü Premium",
    ShortDescription = "Sessiz ve yumuþak kapanýþ",
    Description = "Detaylý ürün açýklamasý...",
    ProductCode = "YKS-PREM-001",
    CategoryId = 1,
    SubCategoryId = 2,
    IsActive = true,
    IsFeatured = true,
    DisplayOrder = 1
};

await _productService.CreateProductAsync(productDto);
```

## ?? Güvenlik

### Planlanmýþ Özellikler

- [ ] Authentication/Authorization (Identity)
- [ ] Role-based access control
- [ ] Audit logging
- [ ] CSRF protection (mevcut)
- [ ] XSS protection

## ?? Veritabaný

### Migration Komutlarý

```bash
# Yeni migration oluþtur
dotnet ef migrations add MigrationName --project ArmelTrade.Infrastructure --startup-project .

# Migration uygula
dotnet ef database update --project ArmelTrade.Infrastructure --startup-project .

# Migration geri al
dotnet ef migrations remove --project ArmelTrade.Infrastructure --startup-project .
```

## ?? Özelleþtirme

### Tema Deðiþtirme

`wwwroot/css/admin.css` dosyasýný düzenleyerek tema renklerini deðiþtirebilirsiniz.

### Sidebar Öðeleri

`Areas/Admin/Views/Shared/_Layout.cshtml` dosyasýndaki sidebar bölümünü düzenleyin.

## ?? Bilinen Sorunlar

- Görsel yükleme boyutu limiti: 5MB
- Desteklenen görsel formatlarý: jpg, jpeg, png, gif, webp

## ?? Destek

Sorularýnýz için:
- GitHub Issues: [ArmelTrade/issues](https://github.com/yourusername/ArmelTrade/issues)
- Email: support@armeltrade.com

## ?? Lisans

Bu proje MIT lisansý altýnda lisanslanmýþtýr.

## ?? Katkýda Bulunma

1. Fork yapýn
2. Feature branch oluþturun (`git checkout -b feature/AmazingFeature`)
3. Commit yapýn (`git commit -m 'Add some AmazingFeature'`)
4. Push yapýn (`git push origin feature/AmazingFeature`)
5. Pull Request açýn

## ?? Dökümantasyon

Detaylý dökümantasyon için `/docs` klasörüne bakýn.

## ?? Gelecek Özellikler

- [ ] Toplu ürün içe aktarma (Excel/CSV)
- [ ] Ürün stok yönetimi
- [ ] Fiyat yönetimi
- [ ] Sipariþ yönetimi
- [ ] Müþteri yönetimi
- [ ] Raporlama paneli
- [ ] SEO optimizasyonu araçlarý
- [ ] E-posta bildirimleri
- [ ] Çoklu dil desteði

---

**Armel Trade** - Profesyonel E-Ticaret Yönetim Sistemi
