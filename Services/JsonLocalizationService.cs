using System.Text;
using System.Text.Json;

namespace ArmelTrade.Services
{
    public interface IJsonLocalizationService
    {
        string GetString(string key);
        string GetString(string section, string key);
        string CurrentCulture { get; }
    }

    public class JsonLocalizationService : IJsonLocalizationService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly Dictionary<string, Dictionary<string, object>> _allTranslations;

        public string CurrentCulture
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext != null)
                {
                    var cultureCookie = httpContext.Request.Cookies["culture"];
                    if (!string.IsNullOrEmpty(cultureCookie) && new[] { "tr", "en", "ru" }.Contains(cultureCookie))
                    {
                        return cultureCookie;
                    }
                }
                return "tr"; // Varsayýlan dil
            }
        }

        public JsonLocalizationService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
            _allTranslations = new Dictionary<string, Dictionary<string, object>>();

            // Tüm dil dosyalarýný önceden yükle
            LoadAllTranslations();
        }

        private void LoadAllTranslations()
        {
            var cultures = new[] { "tr", "en", "ru" };
            foreach (var culture in cultures)
            {
                var filePath = Path.Combine(_env.WebRootPath, "locales", $"{culture}.json");
                if (File.Exists(filePath))
                {
                    //UTF-8 encoding ile oku
                    var json = File.ReadAllText(filePath, Encoding.UTF8);
                    var translations = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                    if (translations != null)
                    {
                        _allTranslations[culture] = translations;
                    }
                }
            }
        }

        private Dictionary<string, object>? GetCurrentTranslations()
        {
            var culture = CurrentCulture;
            if (_allTranslations.ContainsKey(culture))
            {
                return _allTranslations[culture];
            }
            // Fallback to Turkish
            return _allTranslations.ContainsKey("tr") ? _allTranslations["tr"] : null;
        }

        public string GetString(string key)
        {
            var translations = GetCurrentTranslations();
            if (translations == null) return key;

            try
            {
                var keys = key.Split('.');
                object? current = translations;

                foreach (var k in keys)
                {
                    if (current is JsonElement element)
                    {
                        if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty(k, out var prop))
                        {
                            current = prop;
                        }
                        else
                        {
                            return key;
                        }
                    }
                    else if (current is Dictionary<string, object> dict)
                    {
                        if (dict.TryGetValue(k, out var value))
                        {
                            current = value;
                        }
                        else
                        {
                            return key;
                        }
                    }
                }

                if (current is JsonElement finalElement)
                {
                    return finalElement.GetString() ?? key;
                }

                return current?.ToString() ?? key;
            }
            catch
            {
                return key;
            }
        }

        public string GetString(string section, string key)
        {
            return GetString($"{section}.{key}");
        }
    }
}