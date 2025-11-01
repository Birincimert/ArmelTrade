using ArmelTrade.Application.Services;
using ArmelTrade.Application.Services.Admin;
using ArmelTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Infrastructure.Repositories;
using AutoMapper;
using ArmelTrade.Application.Mappers;
using ArmelTrade.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using ArmelTrade.Services; // YENÝ - Localization için

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURATION SERVICES (SERVÝS TANIMLAMALARI) ---

// SQLite Baðlantý String'i: Veritabaný dosyasýný projenin kökünde oluþturur.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                     ?? "Data Source=ArmelTrade.db";

// DBContext'i servislere ekleme
builder.Services.AddDbContext<ArmelTradeDbContext>(options =>
    options.UseSqlite(connectionString, b => b.MigrationsAssembly(typeof(ArmelTradeDbContext).Assembly.FullName)));

// Identity Configuration - DDD Uyumlu
builder.Services.AddIdentity<AdminUser, IdentityRole>(options =>
{
    // Password settings - Business Rules
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false; // Admin için email confirmation gerekli deðil
})
.AddEntityFrameworkStores<ArmelTradeDbContext>()
.AddDefaultTokenProviders();

// Cookie Configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Admin/Account/Login";
    options.LogoutPath = "/Admin/Account/Logout";
    options.AccessDeniedPath = "/Admin/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
});

// HttpContextAccessor - Authentication ve Localization için gerekli
builder.Services.AddHttpContextAccessor();

// --- YENÝ: JSON Localization Service ---
builder.Services.AddSingleton<IJsonLocalizationService, JsonLocalizationService>();

// Session için (dil tercihini saklamak için)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --- ÖNEMLÝ: DI (BAÐIMLILIK ENJEKSÝYONU) KAYITLARI ---

// 1. AutoMapper'ý kurma (Diðer servislerden önce olmalý!)
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// 2. Repositories - Infrastructure Layer
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();

// 3. Public Services - Application Layer
builder.Services.AddScoped<IProductService, ProductService>();

// 4. Admin Management Services - Application Layer
builder.Services.AddScoped<ICategoryManagementService, CategoryManagementService>();
builder.Services.AddScoped<ISubCategoryManagementService, SubCategoryManagementService>();
builder.Services.AddScoped<IProductManagementService, ProductManagementService>();
builder.Services.AddScoped<IProductImageManagementService, ProductImageManagementService>();

// 5. Authentication Service - Application Layer
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// Razor Pages ve Controller hizmetlerini ekleme
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Admin paneli için Razor Pages desteði

// --- 2. BUILD AND RUN ---

var app = builder.Build();

// Initialize Database and Roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await InitializeDatabase(services);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabaný baþlatýlýrken bir hata oluþtu.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// YENÝ: Session middleware (UseRouting öncesinde)
app.UseSession();

app.UseRouting();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// ÖNEMLÝ: Route sýralamasý düzeltildi - Admin önce gelmeli!
app.MapControllerRoute(
    name: "adminArea",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Razor Pages route'larýný aktif et

app.Run();

// Database Initialization Helper
static async Task InitializeDatabase(IServiceProvider serviceProvider)
{
    var context = serviceProvider.GetRequiredService<ArmelTradeDbContext>();
    var userManager = serviceProvider.GetRequiredService<UserManager<AdminUser>>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Veritabanýný oluþtur veya güncelle
    await context.Database.MigrateAsync();

    // Admin rolünü oluþtur
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Varsayýlan admin kullanýcýsýný oluþtur (sadece ilk çalýþtýrmada)
    var adminEmail = "admin@armeltrade.com";
    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var adminUser = new AdminUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "User",
            EmailConfirmed = true,
            IsActive = true
        };

        var result = await userManager.CreateAsync(adminUser, "Admin123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}
