# ?? ArmelTrade - Mobilya Aksesuarlarý E-Ticaret Yönetim Sistemi

**Durum:** ? Production Ready
**Version:** 2.0.0 (Clean)
**.NET Version:** 8.0
**Architecture:** Clean Architecture with DDD

---

## ?? Ýçerik

- [Proje Yapýsý](#proje-yapýsý)
- [Kurulum](#kurulum)
- [Kullaným](#kullaným)
- [Admin Panel](#admin-panel)
- [Özellikler](#özellikler)

---

## ??? Proje Yapýsý

```
ArmelTrade/
??? ArmelTrade.Web/              # ASP.NET Core Web Application
?   ??? Controllers/             # Public API Controllers
?   ??? Views/                   # Public Views (Razor)
?   ??? Areas/Admin/             # Admin Panel Area
?   ??? wwwroot/                 # Static Files (CSS, JS)
?
??? ArmelTrade.Domain/           # Domain Layer
?   ??? Entities/                # Domain Entities
?       ??? Category
?       ??? SubCategory
?       ??? Product
?       ??? ProductImage
?
??? ArmelTrade.Application/      # Application Layer
?   ??? Services/                # Business Logic
?   ??? Repositories/            # Repository Interfaces
?   ??? DTOs/                    # Data Transfer Objects
?   ??? Mappers/                 # AutoMapper Profiles
?
??? ArmelTrade.Infrastructure/   # Infrastructure Layer
    ??? Repositories/            # Repository Implementations
    ??? Data/                    # Database Context
    ??? Migrations/              # EF Core Migrations
```

---

## ?? Kurulum

### 1. Projeyi Clone Et
```bash
git clone <repository-url>
cd ArmelTrade
```

### 2. Dependencies Yükle
```bash
dotnet restore
```

### 3. Database Oluþtur
```bash
dotnet ef database update
```

### 4. Projeyi Çalýþtýr
```bash
dotnet run
```

Tarayýcýnda açýn: `https://localhost:5001`

---

## ?? Kullaným

### ?? Genel Sitesi

- **Ana Sayfa:** `https://localhost:5001/`
  - Öne çýkan ürünleri gösterir
  
- **Tüm Ürünler:** `https://localhost:5001/Products`
  - Kategori/Alt kategori filtrelemesi
  
- **Ürün Detayý:** `https://localhost:5001/ProductDetail/{id}`
  - Ürün bilgileri, görseller
  
- **Arama:** Navbar'da arama çubuðu
  - Real-time öneriler (3+ harf)
  
- **Ýletiþim:** `https://localhost:5001/Contact`
  - Mesaj formu
  
- **Hakkýmýzda:** `https://localhost:5001/About`

---

## ?? Admin Panel

### Giriþ
```
URL:      https://localhost:5001/Admin
Email:    admin@armeltrade.com
Password: Admin123!
```

### Yönetilebilen Ýçerikler

#### ?? Kategoriler
- Yeni kategori oluþturma
- Kategori düzenleme
- Kategori silme
- Aktif/Pasif durumu ayarlama
- Otomatik slug oluþturma

#### ?? Alt Kategoriler
- Kategoriye baðlý alt kategoriler
- Filtreleme combobox'larý
- Otomatik slug oluþturma (Türkçe karakter dönüþümü)

#### ?? Ürünler
- Ürün oluþturma, düzenleme, silme
- Kategori & Alt Kategori seçimi
- **Þu andaki filtreleme:**
  - Kategori combobox (Ürünler sayfasýnýn saðýnda)
  - Alt kategori combobox
  - Filtreleri sýfýrla butonu

#### ??? Ürün Görselleri
- Çoklu görsel yükleme
- Ana görsel belirleme
- Görsel silme
- Alt metin (SEO) ekleme

#### ?? Kullanýcýlar
- Admin kullanýcý listesi
- Yeni admin ekleme
- Kullanýcý aktif/pasif yapma

---

## ? Özellikler

### Backend (? Tamamlanmýþ)

- ? **DDD Architecture** - Domain-Driven Design
- ? **SOLID Principles** - Clean, maintainable code
- ? **Repository Pattern** - Data access abstraction
- ? **Service Layer** - Business logic separation
- ? **Async/Await** - Performance optimized
- ? **ASP.NET Core Identity** - Authentication & Authorization
- ? **EF Core** - Database ORM
- ? **Role-based Access** - Admin authorization
- ? **CSRF Protection** - Anti-forgery tokens
- ? **Input Validation** - Server-side validation

### Frontend (? Tamamlanmýþ)

- ? **Modern UI** - Red/White/Black theme
- ? **Responsive Design** - Mobile, tablet, desktop
- ? **Bootstrap 5** - Professional components
- ? **Admin Panel** - Complete CRUD operations
- ? **Search Functionality** - Real-time suggestions
- ? **Pagination** - Future ready
- ? **Category Navigation** - Mega menu
- ? **Product Filtering** - Category & subcategory

---

## ?? Admin Panel Operasyonlarý

### Kategori Yönetimi
```
Dashboard > Kategoriler
??? Yeni Kategori Ekle
??? Kategori Düzenle
??? Kategori Sil
??? Aktif/Pasif Durumu Deðiþtir
```

### Ürün Yönetimi
```
Dashboard > Ürünler
??? Tüm Ürünler (Filtreleme ile)
??? Yeni Ürün Ekle
??? Ürün Düzenle
??? Görseller Yönet
?   ??? Görsel Yükle
?   ??? Ana Görsel Belirle
?   ??? Görsel Sil
??? Ürün Sil
```

### Alt Kategori Filtreleme
```
Ürünler Sayfasýnýn Baþýnda:
??? Kategori Combobox (dropdown)
??? Alt Kategori Combobox (dropdown)
??? Sýfýrla Butonu
```

---

## ?? Teknik Detaylar

### Database
- **Type:** SQLite
- **Location:** `app.db`
- **Migrations:** EF Core Migrations

### Security
- Password Policy: Min 6 char, uppercase, lowercase, digit
- Account Lockout: 5 failed attempts, 15 min lockout
- CSRF Protection: Anti-forgery tokens
- Role-based Authorization: Admin only

### Performance
- Async operations throughout
- Database caching ready
- Lazy loading disabled (explicit loading)
- Response caching attributes

---

## ?? Notlar

- Contact formu þu an log kaydý yapýyor (email servisi eklenebilir)
- Database otomatik migration ile oluþturulur
- Admin hesabý seed data'dan gelir
- Türkçe karakter desteði tam

---

## ?? Gelecek Geliþtirmeler

- [ ] Email notification servisi
- [ ] Pagination sistemi
- [ ] SEO meta tags
- [ ] Caching implementation
- [ ] API endpoints
- [ ] Multi-language support
- [ ] Analytics dashboard
- [ ] Review/Rating system

---

**?? Proje hazýr! Sorun olursa bildirin.**
