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
using ArmelTrade.Services; // YENİ - Localization için

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURATION SERVICES (SERVİS TANIMLAMALARI) ---

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                     ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// DBContext'i servislere ekleme
builder.Services.AddDbContext<ArmelTradeDbContext>(options =>
{
    if (builder.Environment.IsProduction())
    {
        // Production'da MySQL kullan (Pomelo provider)
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 35));
        options.UseMySql(connectionString, serverVersion,
            mysqlOptions =>
            {
                mysqlOptions.MigrationsAssembly(typeof(ArmelTradeDbContext).Assembly.FullName);
                mysqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null);
            });
    }
    else
    {
        // Development'da SQL Server kullan (SSMS)
        options.UseSqlServer(connectionString,
            sqlServerOptions =>
            {
                sqlServerOptions.MigrationsAssembly(typeof(ArmelTradeDbContext).Assembly.FullName);
                sqlServerOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);
            });
    }
});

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
    options.SignIn.RequireConfirmedEmail = false; // Admin için email confirmation gerekli değil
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

// --- YENİ: JSON Localization Service ---
builder.Services.AddSingleton<IJsonLocalizationService, JsonLocalizationService>();

// Session için (dil tercihini saklamak için)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --- ÖNEMLİ: DI (BAĞIMLILIK ENJEKSİYONU) KAYITLARI ---

// 1. AutoMapper'ı kurma (Diğer servislerden önce olmalı!)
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
builder.Services.AddRazorPages(); // Admin paneli için Razor Pages desteği

// --- 2. BUILD AND RUN ---

var app = builder.Build();

// Initialize Database and Roles
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // ✅ Configuration'ı burada alıyoruz
        var configuration = services.GetRequiredService<IConfiguration>();
        await InitializeDatabase(services, configuration);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabanı başlatılırken bir hata oluştu.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();

    // Security Headers
    app.Use(async (context, next) =>
    {
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");

        // UTF-8 encoding zorla
        context.Response.Headers["Content-Type"] = "text/html; charset=utf-8";

        await next();
    });
}
else
{
    app.UseDeveloperExceptionPage();
}

// HTTPS yönlendirmesi her ortamda
app.UseHttpsRedirection();

app.UseStaticFiles();

// YENİ: Session middleware (UseRouting öncesinde)
app.UseSession();

app.UseRouting();

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// ÖNEMLİ: Route sıralaması düzeltildi - Admin önce gelmeli!
app.MapControllerRoute(
    name: "adminArea",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Razor Pages route'larını aktif et

app.Run();

// Database Initialization Helper
// ✅ Configuration parametresi eklendi
static async Task InitializeDatabase(IServiceProvider serviceProvider, IConfiguration configuration)
{
    var context = serviceProvider.GetRequiredService<ArmelTradeDbContext>();
    var userManager = serviceProvider.GetRequiredService<UserManager<AdminUser>>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

    // Veritabanını oluştur veya güncelle
    await context.Database.MigrateAsync();

    // Admin rolünü oluştur
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    // Varsayılan admin kullanıcısını oluştur (sadece ilk çalıştırmada)
    var adminEmail = "admin@armeltrade.com";
    // ✅ Configuration'dan şifreyi alıyoruz
    var adminPassword = configuration["AdminCredentials:Password"] ?? "Admin123!";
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

        var result = await userManager.CreateAsync(adminUser, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}