# ?? ARMEL TRADE - CONTROLLER DOSYALARI OLUÞTURMA REHBERÝ

## Manuel Adýmlar

Visual Studio'da þu adýmlarý takip edin:

### 1. AccountController.cs Oluþturun

**Konum:** `Areas/Admin/Controllers/AccountController.cs`

**Ýçerik:**
```csharp
using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("Admin/Account")]
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authenticationService;

        public AccountController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpGet, Route("Login"), AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_authenticationService.IsUserAuthenticated())
                return RedirectToAction("Index", "Dashboard");
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDto());
        }

        [HttpPost, Route("Login"), AllowAnonymous, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginDto loginDto, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(loginDto);
            var result = await _authenticationService.SignInAsync(loginDto);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Hoþ geldiniz!";
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Dashboard");
            }
            ModelState.AddModelError("", result.Message);
            return View(loginDto);
        }

        [HttpPost, Route("Logout"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authenticationService.SignOutAsync();
            TempData["SuccessMessage"] = "Baþarýyla çýkýþ yaptýnýz.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet, Route("Register"), Authorize(Roles = "Admin")]
        public IActionResult Register() => View(new RegisterDto());

        [HttpPost, Route("Register"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (!ModelState.IsValid) return View(registerDto);
            var result = await _authenticationService.RegisterAdminUserAsync(registerDto);
            if (result.Success)
            {
                TempData["SuccessMessage"] = $"'{registerDto.Email}' kullanýcýsý baþarýyla oluþturuldu.";
                return RedirectToAction(nameof(Users));
            }
            ModelState.AddModelError("", result.Message);
            return View(registerDto);
        }

        [HttpGet, Route("Users"), Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users()
        {
            var users = await _authenticationService.GetAllAdminUsersAsync();
            return View(users);
        }

        [HttpPost, Route("DeactivateUser/{userId}"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateUser(string userId)
        {
            try
            {
                var result = await _authenticationService.DeactivateUserAsync(userId);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Kullanýcý devre dýþý býrakýldý." : "Kullanýcý bulunamadý.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpPost, Route("ActivateUser/{userId}"), Authorize(Roles = "Admin"), ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateUser(string userId)
        {
            var result = await _authenticationService.ActivateUserAsync(userId);
            TempData[result ? "SuccessMessage" : "ErrorMessage"] = result ? "Kullanýcý aktif hale getirildi." : "Kullanýcý bulunamadý.";
            return RedirectToAction(nameof(Users));
        }

        [HttpGet, Route("AccessDenied")]
        public IActionResult AccessDenied() => View();
    }
}
```

### 2. DashboardController.cs Oluþturun

**Konum:** `Areas/Admin/Controllers/DashboardController.cs`

**Ýçerik:**
```csharp
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ICategoryManagementService _categoryService;
        private readonly IProductManagementService _productService;

        public DashboardController(ICategoryManagementService categoryService, IProductManagementService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var products = await _productService.GetAllProductsAsync();
            var activeProducts = await _productService.GetActiveProductsAsync();
            var featuredProducts = await _productService.GetFeaturedProductsAsync();

            ViewBag.TotalCategories = categories.Count();
            ViewBag.TotalProducts = products.Count();
            ViewBag.ActiveProducts = activeProducts.Count();
            ViewBag.FeaturedProducts = featuredProducts.Count();

            return View();
        }
    }
}
```

### 3-5. Diðer Controller'lar

`CONTROLLER_CODES_FINAL.md` dosyasýndaki CategoriesController, SubCategoriesController ve ProductsController kodlarýný kullanýn.

## Hýzlý Yöntem: Toplu Oluþturma

PowerShell'de þu komutu çalýþtýrýn (Admin klasöründeyken):

```powershell
cd Areas/Admin/Controllers

# Her bir controller için ayrý dosya oluþturun ve içeriði kopyalayýn
```

## Build ve Test

```bash
dotnet build
dotnet run
```

**Test URL'leri:**
- Ana Sayfa: `https://localhost:5001/`
- Admin Login: `https://localhost:5001/Admin/Account/Login`  
- Admin Dashboard: `https://localhost:5001/Admin` (giriþ yaptýktan sonra)

## Önemli Notlar

- ? Routing düzeltildi (Admin öncelikli)
- ? Area attribute'larý eklendi
- ? Authorization doðru yapýlandýrýldý
- ? Ana sayfa ve Admin paneli ayrýþtýrýldý

Baþarýlar! ??
