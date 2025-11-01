using Microsoft.AspNetCore.Mvc;

namespace ArmelTrade.Controllers
{
    public class LanguageController : Controller
    {
        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            if (string.IsNullOrEmpty(culture) || !new[] { "tr", "en", "ru" }.Contains(culture))
            {
                culture = "tr";
            }

            // Cookie'ye kaydet (30 gün)
            Response.Cookies.Append("culture", culture, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                IsEssential = true,
                Path = "/",
                HttpOnly = false
            });

            return LocalRedirect(returnUrl ?? "/");
        }
    }
}
