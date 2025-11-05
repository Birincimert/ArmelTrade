using ArmelTrade.Application.Mappers;
using ArmelTrade.Application.Repositories;
using ArmelTrade.Application.Services;
using ArmelTrade.Application.Services.Admin;
using ArmelTrade.Domain.Entities;
using ArmelTrade.Infrastructure.Data;
using ArmelTrade.Infrastructure.Repositories;
using ArmelTrade.Services;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURATION SERVICES ---

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// DBContext - Dev: SQL Server, Prod: MySQL 5.1
builder.Services.AddDbContext<ArmelTradeDbContext>(options =>
{
    if (builder.Environment.IsProduction())
    {
        var serverVersion = new MySqlServerVersion(new Version(5, 1, 73));
        
        options.UseMySql(connectionString, serverVersion, mySql =>
        {
            mySql.MigrationsAssembly(typeof(ArmelTradeDbContext).Assembly.FullName);
            mySql.CommandTimeout(120);
            mySql.EnableStringComparisonTranslations();
            
            // UTF8 zorlamak için (Pomelo 8.0+)
            // Eğer bu satır hata verirse yoruma alın
            // mySql.CharSet(CharSet.Utf8);
        });

        options.EnableDetailedErrors(true);
    }
    else
    {
        options.UseSqlServer(connectionString, sqlServerOptions =>
        {
            sqlServerOptions.MigrationsAssembly(typeof(ArmelTradeDbContext).Assembly.FullName);
            sqlServerOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
        });
        
        options.EnableSensitiveDataLogging(true);
        options.EnableDetailedErrors(true);
    }
});

// Identity Configuration
builder.Services.AddIdentity<AdminUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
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

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IJsonLocalizationService, JsonLocalizationService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
builder.Services.AddScoped<IProductImageRepository, ProductImageRepository>();

// Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryManagementService, CategoryManagementService>();
builder.Services.AddScoped<ISubCategoryManagementService, SubCategoryManagementService>();
builder.Services.AddScoped<IProductManagementService, ProductManagementService>();
builder.Services.AddScoped<IProductImageManagementService, ProductImageManagementService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// --- 2. BUILD AND RUN ---

var app = builder.Build();

// Initialize Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        await InitializeDatabase(services, configuration, logger);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabanı başlatılırken bir hata oluştu.");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();

    app.Use(async (context, next) =>
    {
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Append("X-Frame-Options", "DENY");
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
        context.Response.Headers["Content-Type"] = "text/html; charset=utf-8";
        await next();
    });
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "adminArea",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}",
    defaults: new { area = "Admin" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

// Database Initialization Helper
// InitializeDatabase fonksiyonunu SADELEŞTIRIN:

static async Task InitializeDatabase(IServiceProvider serviceProvider, IConfiguration configuration, ILogger logger)
{
    try
    {
        // SADECE DOĞRULAMA YAP - OTOMATİK OLUŞTURMA YAPMA
        var userManager = serviceProvider.GetRequiredService<UserManager<AdminUser>>();

        var adminEmail = "admin@armeltrade.com";
        var existingUser = await userManager.FindByEmailAsync(adminEmail);

        if (existingUser != null)
        {
            logger.LogInformation($"Admin kullanıcısı mevcut: {adminEmail}");
        }
        else
        {
            logger.LogWarning($"Admin kullanıcısı bulunamadı! Manuel olarak oluşturmanız gerekiyor: {adminEmail}");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Admin kullanıcısı kontrolü sırasında hata oluştu.");
    }
}