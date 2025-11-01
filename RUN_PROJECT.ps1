# ============================================
# ArmelTrade Proje Çalýþtýrma Script'i
# ============================================

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "   ArmelTrade Baþlatýlýyor...       " -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Build kontrolü
Write-Host "[1/3] Proje build ediliyor..." -ForegroundColor Yellow
dotnet build

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "? Build baþarýsýz! Lütfen hatalarý kontrol edin." -ForegroundColor Red
    pause
    exit 1
}

Write-Host "? Build baþarýlý!" -ForegroundColor Green
Write-Host ""

# Veritabaný kontrolü
Write-Host "[2/3] Veritabaný kontrol ediliyor..." -ForegroundColor Yellow

if (Test-Path "ArmelTrade.db") {
    Write-Host "? Veritabaný mevcut!" -ForegroundColor Green
} else {
    Write-Host "??  Veritabaný bulunamadý. Ýlk çalýþtýrmada otomatik oluþturulacak." -ForegroundColor Yellow
}

Write-Host ""

# Proje bilgileri
Write-Host "[3/3] Proje bilgileri:" -ForegroundColor Yellow
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Ana Site      : https://localhost:5001" -ForegroundColor White
Write-Host "Admin Panel   : https://localhost:5001/Admin" -ForegroundColor White
Write-Host ""
Write-Host "Admin Giriþ:" -ForegroundColor Green
Write-Host "  Email    : admin@armeltrade.com" -ForegroundColor White
Write-Host "  Password : Admin123!" -ForegroundColor White
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "?? Proje baþlatýlýyor..." -ForegroundColor Green
Write-Host ""
Write-Host "??  NOT: Tarayýcý otomatik açýlacak. Kapatmak için Ctrl+C yapýn." -ForegroundColor Yellow
Write-Host ""

# Projeyi çalýþtýr
Start-Sleep -Seconds 2
dotnet run

# Hata durumunda
if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "? Proje baþlatýlamadý! Lütfen hatalarý kontrol edin." -ForegroundColor Red
    pause
}
