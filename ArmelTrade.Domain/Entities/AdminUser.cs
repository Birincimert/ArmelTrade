using Microsoft.AspNetCore.Identity;

namespace ArmelTrade.Domain.Entities
{
    /// <summary>
    /// Admin Kullanýcý Entity - Identity tabanlý
    /// DDD: User Aggregate Root
    /// </summary>
    public class AdminUser : IdentityUser
    {
        // Ek Domain Properties
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Domain Methods
        public string GetFullName() => $"{FirstName} {LastName}";

        public void RecordLogin()
        {
            LastLoginAt = DateTime.UtcNow;
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
