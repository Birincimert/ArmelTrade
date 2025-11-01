-- ============================================
-- ArmelTrade Örnek Veri Ekleme Script'i
-- SQLite Veritabaný için
-- DDD Best Practices uyumlu
-- ============================================

-- NOT: Bu script'i çalýþtýrmadan önce projeyi çalýþtýrýp migration'larýn
-- otomatik olarak uygulanmasýný bekleyin (Program.cs'deki InitializeDatabase)

-- ============================================
-- 1. KATEGORÝLER (Categories)
-- ============================================

INSERT INTO Categories (Name, Slug, Description, DisplayOrder, IsActive) VALUES
('Mobilya Aksesuarlarý', 'mobilya-aksesuarlari', 'Mobilya üretimi için gerekli tüm aksesuarlar', 1, 1),
('Bahçe Mobilyasý', 'bahce-mobilyasi', 'Dýþ mekan ve bahçe mobilyasý ürünleri', 2, 1),
('Ofis Mobilyasý', 'ofis-mobilyasi', 'Ofis ve çalýþma alanlarý için mobilya çözümleri', 3, 1),
('Mutfak Donanýmlarý', 'mutfak-donanimlari', 'Mutfak mobilyalarý için özel ürünler', 4, 1),
('Yatak Odasý', 'yatak-odasi', 'Yatak odasý mobilya aksesuarlarý', 5, 1),
('Oturma Grubu', 'oturma-grubu', 'Salon ve oturma odasý ürünleri', 6, 1);

-- ============================================
-- 2. ALT KATEGORÝLER (SubCategories)
-- ============================================

INSERT INTO SubCategories (CategoryId, Name, Slug, Description, DisplayOrder, IsActive) VALUES
-- Mobilya Aksesuarlarý (CategoryId: 1)
(1, 'Menteþeler', 'menteseler', 'Çeþitli mobilya menteþeleri', 1, 1),
(1, 'Kulplar', 'kulplar', 'Kapak ve çekmece kulplarý', 2, 1),
(1, 'Tekerlekler', 'tekerlekler', 'Mobilya tekerlekleri ve kapaklý tekerlekler', 3, 1),
(1, 'Raylar', 'raylar', 'Çekmece ve sürgü raylarý', 4, 1),

-- Bahçe Mobilyasý (CategoryId: 2)
(2, 'Bahçe Masalarý', 'bahce-masalari', 'Dýþ mekan masalarý', 1, 1),
(2, 'Bahçe Sandalyeleri', 'bahce-sandalyeleri', 'Bahçe ve balkon sandalyeleri', 2, 1),

-- Ofis Mobilyasý (CategoryId: 3)
(3, 'Ofis Masalarý', 'ofis-masalari', 'Çalýþma masalarý', 1, 1),
(3, 'Ofis Koltuklarý', 'ofis-koltuklari', 'Ergonomik ofis koltuklarý', 2, 1),

-- Mutfak Donanýmlarý (CategoryId: 4)
(4, 'Mutfak Dolabý', 'mutfak-dolabi', 'Mutfak dolap sistemleri', 1, 1),
(4, 'Çekmece Sistemleri', 'cekmece-sistemleri', 'Mutfak çekmece mekanizmalarý', 2, 1);

-- ============================================
-- 3. ÜRÜNLER (Products)
-- ============================================

INSERT INTO Products (Name, ShortDescription, Description, ProductCode, DisplayOrder, IsActive, IsFeatured, CategoryId, SubCategoryId) VALUES
-- Mobilya Aksesuarlarý Ürünleri
('Hidrolik Menteþe Premium', 
 'Yavaþ kapanan hidrolik menteþe sistemi', 
 'Premium kalite hidrolik menteþe. Sessiz ve yumuþak kapanýþ mekanizmasý. 100.000 açýlma-kapanma garantisi. Paslanmaz çelik gövde. Tüm standart dolaplara uyumlu.', 
 'MNT-001', 1, 1, 1, 1, 1),

('Modern Krom Kulp 128mm', 
 'Þýk ve modern tasarým krom kulp', 
 'Modern tasarým krom kaplama kulp. 128mm vidalama aralýðý. Paslanmaz çelik malzeme. Mutfak ve gardrop için ideal. Kolay montaj.', 
 'KLP-002', 2, 1, 1, 1, 2),

('Sessiz Çekmece Rayý 45cm', 
 'Tam çýkýþlý sessiz kapanýþlý ray', 
 'Tam çýkýþlý çekmece rayý. Soft-close (sessiz kapanýþ) özellikli. 45 kg taþýma kapasitesi. Saðlam çelik konstrüksiyon. Kolay montaj.', 
 'RAY-003', 3, 1, 1, 1, 4),

('Mobilya Tekerleði Döner 50mm', 
 'Frenli döner mobilya tekerleði', 
 'Saðlam döner tekerlek. Fren mekanizmalý. 50mm çap. 60 kg taþýma kapasitesi. Sessiz yumuþak kauçuk. Zemin koruma özellikli.', 
 'TKR-004', 4, 1, 0, 1, 3),

-- Bahçe Mobilyasý Ürünleri
('Bahçe Masasý Aluminyum', 
 'Dayanýklý aluminyum bahçe masasý', 
 'Hava koþullarýna dayanýklý aluminyum masa. Paslanmaz malzeme. Kolay temizlenir. 150x90 cm boyutlarýnda. 6 kiþilik.?UV koruma özellikli.', 
 'BHC-005', 5, 1, 1, 2, 5),

('Katlanýr Bahçe Sandalyesi', 
 'Pratik katlanýr sandalye', 
 'Katlanabilir tasarým. Aluminyum çerçeve. Textilene kumaþ. Hava koþullarýna dayanýklý. Kolay depolama. Ergonomik sýrt desteði.', 
 'BHC-006', 6, 1, 1, 2, 6),

-- Ofis Mobilyasý Ürünleri
('Yönetici Ofis Masasý 160cm', 
 'Modern yönetici çalýþma masasý', 
 'Modern tasarým ofis masasý. 160x80 cm çalýþma alaný. Melamin kaplý MDF. Çelik ayak yapýsý. Kablo geçiþ sistemi. Kolay montaj.', 
 'OFS-007', 7, 1, 1, 3, 7),

('Ergonomik Ofis Koltuðu', 
 'Ayarlanabilir ergonomik koltuk', 
 'Tam ergonomik tasarým. Ayarlanabilir yükseklik ve kol desteði. Bel desteði. Nefes alabilen mesh kumaþ. Sessiz tekerlek sistemi. Uzun süreli çalýþma konforu.', 
 'OFS-008', 8, 1, 1, 3, 8),

-- Mutfak Donanýmlarý
('Mutfak Dolabý Soft-Close', 
 'Sessiz kapanýþlý mutfak dolabý', 
 'Sessiz kapanýþ mekanizmalý dolap. MDF gövde. Melamin kaplama. Hidrolik menteþe. Su geçirmez. Kolay temizlik. 80x60 cm boyutlarýnda.', 
 'MTF-009', 9, 1, 0, 4, 9),

('Çekmece Organizeri Set', 
 'Pratik mutfak çekmece düzenleyici', 
 'Ayarlanabilir çekmece organizasyonu. Plastik malzeme. Kaymaz taban. Kolay temizlenir. Çeþitli bölmeler. Beslenmeye uygun malzeme.', 
 'MTF-010', 10, 1, 0, 4, 10),

-- Yatak Odasý Ürünleri
('Gardrop Aynasý Sürgülü', 
 'Sürgü sistemli gardrop aynasý', 
 '4mm kalýnlýk gümüþ ayna. Alüminyum çerçeve. Sessiz sürgü ray sistemi. 180x60 cm boyutunda. Kolay montaj. Parmak izi tutmaz kaplama.', 
 'YTO-011', 11, 1, 1, 5, NULL),

-- Oturma Grubu Ürünleri
('Modern Kanepe Ayaðý Set', 
'Metal kanepe ayaðý takýmý', 
'Modern tasarým metal ayak. 4 adet set. Mat siyah renk. Zemin koruyucu baþlýk. 15 cm yükseklik. Kolay vidalama. 200 kg taþýma kapasitesi.', 
'OTR-012', 12, 1, 1, 6, NULL);

-- ============================================
-- 4. ÜRÜN GÖRSELLERÝ (ProductImages)
-- ============================================
-- NOT: Gerçek görselleri wwwroot/uploads/products klasörüne yükledikten sonra
-- aþaðýdaki path'leri güncelleyin

INSERT INTO ProductImages (ProductId, FilePath, AltText, DisplayOrder, IsPrimary) VALUES
-- Hidrolik Menteþe görselleri
(1, '/uploads/products/mentese-1.jpg', 'Hidrolik Menteþe Ön Görünüm', 1, 1),
(1, '/uploads/products/mentese-2.jpg', 'Hidrolik Menteþe Yan Görünüm', 2, 0),

-- Modern Krom Kulp görselleri
(2, '/uploads/products/kulp-1.jpg', 'Krom Kulp Detay', 1, 1),
(2, '/uploads/products/kulp-2.jpg', 'Krom Kulp Montaj', 2, 0),

-- Çekmece Rayý görselleri
(3, '/uploads/products/ray-1.jpg', 'Çekmece Rayý', 1, 1),

-- Tekerlek görselleri
(4, '/uploads/products/tekerlek-1.jpg', 'Mobilya Tekerleði', 1, 1),

-- Bahçe Masasý görselleri
(5, '/uploads/products/bahce-masa-1.jpg', 'Bahçe Masasý', 1, 1),
(5, '/uploads/products/bahce-masa-2.jpg', 'Bahçe Masasý Detay', 2, 0),

-- Bahçe Sandalyesi görselleri
(6, '/uploads/products/bahce-sandalye-1.jpg', 'Katlanýr Sandalye', 1, 1),

-- Ofis Masasý görselleri
(7, '/uploads/products/ofis-masa-1.jpg', 'Yönetici Masasý', 1, 1),
(7, '/uploads/products/ofis-masa-2.jpg', 'Yönetici Masasý Detay', 2, 0),

-- Ofis Koltuðu görselleri
(8, '/uploads/products/ofis-koltuk-1.jpg', 'Ergonomik Koltuk', 1, 1),
(8, '/uploads/products/ofis-koltuk-2.jpg', 'Ergonomik Koltuk Yan Görünüm', 2, 0),

-- Mutfak Dolabý görselleri
(9, '/uploads/products/mutfak-dolap-1.jpg', 'Mutfak Dolabý', 1, 1),

-- Çekmece Organizeri görselleri
(10, '/uploads/products/organizer-1.jpg', 'Çekmece Organizeri', 1, 1),

-- Gardrop Aynasý görselleri
(11, '/uploads/products/ayna-1.jpg', 'Sürgülü Ayna', 1, 1),
(11, '/uploads/products/ayna-2.jpg', 'Sürgülü Ayna Detay', 2, 0),

-- Kanepe Ayaðý görselleri
(12, '/uploads/products/kanepe-ayak-1.jpg', 'Modern Kanepe Ayaðý', 1, 1);

-- ============================================
-- VERÝ KONTROL SORULARI
-- ============================================

-- Toplam kategori sayýsý
SELECT COUNT(*) as 'Toplam Kategori' FROM Categories;

-- Toplam alt kategori sayýsý
SELECT COUNT(*) as 'Toplam Alt Kategori' FROM SubCategories;

-- Toplam ürün sayýsý
SELECT COUNT(*) as 'Toplam Ürün' FROM Products;

-- Öne çýkan ürün sayýsý
SELECT COUNT(*) as 'Öne Çýkan Ürünler' FROM Products WHERE IsFeatured = 1;

-- Toplam görsel sayýsý
SELECT COUNT(*) as 'Toplam Görsel' FROM ProductImages;

-- Kategorilere göre ürün daðýlýmý
SELECT c.Name, COUNT(p.Id) as 'Ürün Sayýsý'
FROM Categories c
LEFT JOIN Products p ON c.Id = p.CategoryId
GROUP BY c.Id, c.Name
ORDER BY c.DisplayOrder;

-- ============================================
-- TAMAMLANDI! ?
-- ============================================

-- Artýk þu adresten sitenizi görüntüleyebilirsiniz:
-- https://localhost:5001

-- Admin Panel:
-- https://localhost:5001/Admin
-- Email: admin@armeltrade.com
-- Password: Admin123!
