using ArmelTrade.Application.DTOs.Admin;

namespace ArmelTrade.Application.Services.Admin
{
    /// <summary>
    /// Kimlik Doðrulama Servisi - Ubiquitous Language uyumlu
    /// Admin kullanýcý yönetimi için domain odaklý operasyonlar
    /// </summary>
    public interface IAuthenticationService
    {
        // Giriþ/Çýkýþ Ýþlemleri
        Task<(bool Success, string Message)> SignInAsync(LoginDto loginDto);
        Task SignOutAsync();

        // Kullanýcý Yönetimi
        Task<(bool Success, string Message)> RegisterAdminUserAsync(RegisterDto registerDto);
        Task<AdminUserDto?> GetCurrentUserAsync();
        Task<AdminUserDto?> GetUserByIdAsync(string userId);
        Task<IEnumerable<AdminUserDto>> GetAllAdminUsersAsync();

        // Kullanýcý Durumu
        Task<bool> ActivateUserAsync(string userId);
        Task<bool> DeactivateUserAsync(string userId);
        Task<bool> IsUserActiveAsync(string userId);

        // Þifre Ýþlemleri
        Task<(bool Success, string Message)> ChangePasswordAsync(string userId, string currentPassword, string newPassword);
        Task<(bool Success, string Message)> ResetPasswordAsync(string userId, string newPassword);

        // Doðrulama
        Task<bool> IsEmailAvailableAsync(string email);
        bool IsUserAuthenticated();
    }
}
