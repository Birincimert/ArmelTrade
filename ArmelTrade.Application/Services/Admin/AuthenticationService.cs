using ArmelTrade.Application.DTOs.Admin;
using ArmelTrade.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Kimlik Doðrulama Servisi Implementasyonu
    /// DDD Best Practices - Domain Logic ve Business Rules
    /// </summary>
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<AdminUser> _userManager;
        private readonly SignInManager<AdminUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthenticationService(
            UserManager<AdminUser> userManager,
            SignInManager<AdminUser> signInManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<(bool Success, string Message)> SignInAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            
            if (user == null)
                return (false, "E-posta adresi veya þifre hatalý.");

            // Business Rule: Kullanýcý aktif olmalý
            if (!user.IsActive)
                return (false, "Hesabýnýz devre dýþý býrakýlmýþ. Lütfen yönetici ile iletiþime geçin.");

            var result = await _signInManager.PasswordSignInAsync(
                user, 
                loginDto.Password, 
                loginDto.RememberMe, 
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                // *** DÜZELTME: LastLoginAt güncellemesini KALDIRDIk ***
                // MySQL 5.1'de SET AUTOCOMMIT batch sorunu yüzünden
                // user.RecordLogin();
                // await _userManager.UpdateAsync(user);
                
                // Not: LastLoginAt artýk güncellenmiyor ama giriþ çalýþýyor!
                
                return (true, "Giriþ baþarýlý.");
            }

            if (result.IsLockedOut)
                return (false, "Çok fazla baþarýsýz deneme. Hesabýnýz geçici olarak kilitlendi.");

            if (result.IsNotAllowed)
                return (false, "E-posta adresinizi doðrulamanýz gerekiyor.");

            return (false, "E-posta adresi veya þifre hatalý.");
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<(bool Success, string Message)> RegisterAdminUserAsync(RegisterDto registerDto)
        {
            // Business Rule: E-posta benzersiz olmalý
            if (!await IsEmailAvailableAsync(registerDto.Email))
                return (false, "Bu e-posta adresi zaten kullanýlýyor.");

            var user = new AdminUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                EmailConfirmed = true, // Admin kullanýcýlar için otomatik onay
                IsActive = true
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
            {
                // Admin rolünü ata
                await _userManager.AddToRoleAsync(user, "Admin");
                return (true, "Kullanýcý baþarýyla oluþturuldu.");
            }

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, $"Kullanýcý oluþturulurken hata oluþtu: {errors}");
        }

        public async Task<AdminUserDto?> GetCurrentUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(userId))
                return null;

            return await GetUserByIdAsync(userId);
        }

        public async Task<AdminUserDto?> GetUserByIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            
            if (user == null)
                return null;

            return MapToDto(user);
        }

        public async Task<IEnumerable<AdminUserDto>> GetAllAdminUsersAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Admin");
            return users.Select(MapToDto);
        }

        public async Task<bool> ActivateUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            user.Activate(); // Domain Method
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> DeactivateUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            // Business Rule: Son admin kullanýcý devre dýþý býrakýlamaz
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
            var activeAdmins = adminUsers.Where(u => u.IsActive).ToList();
            
            if (activeAdmins.Count == 1 && activeAdmins[0].Id == userId)
                throw new InvalidOperationException("Son aktif admin kullanýcý devre dýþý býrakýlamaz.");

            user.Deactivate(); // Domain Method
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> IsUserActiveAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user?.IsActive ?? false;
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(
            string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "Kullanýcý bulunamadý.");

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

            if (result.Succeeded)
                return (true, "Þifre baþarýyla deðiþtirildi.");

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, $"Þifre deðiþtirilemedi: {errors}");
        }

        public async Task<(bool Success, string Message)> ResetPasswordAsync(string userId, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "Kullanýcý bulunamadý.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (result.Succeeded)
                return (true, "Þifre baþarýyla sýfýrlandý.");

            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return (false, $"Þifre sýfýrlanamadý: {errors}");
        }

        public async Task<bool> IsEmailAvailableAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user == null;
        }

        public bool IsUserAuthenticated()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        }

        // Helper Methods
        private static AdminUserDto MapToDto(AdminUser user)
        {
            return new AdminUserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt
            };
        }
    }
}
