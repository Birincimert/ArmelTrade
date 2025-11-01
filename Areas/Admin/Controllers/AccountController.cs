using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Application.Services.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Areas.Admin.Controllers
{
    /// <summary>
    /// Account Controller - Authentication & Authorization
    /// DDD: Kimlik doðrulama bounded context'i
    /// Ubiquitous Language: AdminUser, SignIn, SignOut, Register
    /// </summary>
    [Area("Admin")]
    [Route("Admin/Account")]
    public class AccountController : Controller
    {
        private readonly IAuthenticationService _authenticationService;

        public AccountController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // GET: Admin/Account/Login
        [HttpGet]
        [Route("Login")]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (_authenticationService.IsUserAuthenticated())
                return RedirectToAction("Index", "Dashboard");

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginDto());
        }

        // POST: Admin/Account/Login
        [HttpPost]
        [Route("Login")]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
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

        // POST: Admin/Account/Logout
        [HttpPost]
        [Route("Logout")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _authenticationService.SignOutAsync();
            TempData["SuccessMessage"] = "Baþarýyla çýkýþ yaptýnýz.";
            return RedirectToAction(nameof(Login));
        }

        // GET: Admin/Account/Register
        [HttpGet]
        [Route("Register")]
        [Authorize(Roles = "Admin")]
        public IActionResult Register() => View(new RegisterDto());

        // POST: Admin/Account/Register
        [HttpPost]
        [Route("Register")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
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

        // GET: Admin/Account/Users
        [HttpGet]
        [Route("Users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users()
        {
            var users = await _authenticationService.GetAllAdminUsersAsync();
            return View(users);
        }

        // POST: Admin/Account/DeactivateUser
        [HttpPost]
        [Route("DeactivateUser/{userId}")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateUser(string userId)
        {
            try
            {
                var result = await _authenticationService.DeactivateUserAsync(userId);
                TempData[result ? "SuccessMessage" : "ErrorMessage"] = 
                    result ? "Kullanýcý devre dýþý býrakýldý." : "Kullanýcý bulunamadý.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Users));
        }

        // POST: Admin/Account/ActivateUser
        [HttpPost]
        [Route("ActivateUser/{userId}")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateUser(string userId)
        {
            var result = await _authenticationService.ActivateUserAsync(userId);
            TempData[result ? "SuccessMessage" : "ErrorMessage"] = 
                result ? "Kullanýcý aktif hale getirildi." : "Kullanýcý bulunamadý.";
            return RedirectToAction(nameof(Users));
        }

        // GET: Admin/Account/AccessDenied
        [HttpGet]
        [Route("AccessDenied")]
        public IActionResult AccessDenied() => View();
    }
}
