# 🛋️ ArmelTrade - Mobilya Aksesuarları E-Ticaret Yönetim Sistemi

**Durum:** ✅ Production Ready  
**Version:** 2.0.0 (Clean)  
**.NET Version:** 8.0  
**Architecture:** Clean Architecture with DDD  

---

## 📑 İçerik

- [Proje Yapısı](#proje-yapısı)
- [Kurulum](#kurulum)
- [Kullanım](#kullanım)
- [Admin Panel](#admin-panel)
- [Özellikler](#özellikler)
- [Teknik Detaylar](#teknik-detaylar)
- [Gelecek Geliştirmeler](#gelecek-geliştirmeler)

---

## 🏗️ Proje Yapısı

```text
ArmelTrade/
├── ArmelTrade.Web/              # ASP.NET Core Web Application
│   ├── Controllers/             # Public API & MVC Controllers
│   ├── Views/                   # Public Views (Razor)
│   ├── Areas/Admin/             # Admin Panel Area
│   └── wwwroot/                 # Static Files (CSS, JS)
│
├── ArmelTrade.Domain/           # Domain Layer
│   └── Entities/                # Domain Entities
│       ├── Category
│       ├── SubCategory
│       ├── Product
│       └── ProductImage
│
├── ArmelTrade.Application/      # Application Layer
│   ├── Services/                # Business Logic
│   ├── Repositories/            # Repository Interfaces
│   ├── DTOs/                    # Data Transfer Objects
│   └── Mappers/                 # AutoMapper Profiles
│
└── ArmelTrade.Infrastructure/   # Infrastructure Layer
    ├── Repositories/            # Repository Implementations
    ├── Data/                    # Database Context
    └── Migrations/              # EF Core Migrations
