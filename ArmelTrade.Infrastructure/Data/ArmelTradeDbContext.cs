using ArmelTrade.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArmelTrade.Infrastructure.Data
{
    public class ArmelTradeDbContext : IdentityDbContext<AdminUser>
    {
        public ArmelTradeDbContext(DbContextOptions<ArmelTradeDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- MYSQL 5.1 İÇİN OPTİMİZASYON ---

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // STRING kolonları
                var stringProperties = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(string));

                foreach (var property in stringProperties)
                {
                    if (property.IsKey() || property.IsForeignKey())
                    {
                        property.SetMaxLength(191);
                        property.SetColumnType("varchar(191)");
                    }
                    else if (property.IsUniqueIndex())
                    {
                        property.SetMaxLength(191);
                        property.SetColumnType("varchar(191)");
                    }
                    else if (property.GetMaxLength() == null)
                    {
                        property.SetColumnType("text");
                    }
                    else if (property.GetMaxLength() <= 191)
                    {
                        var length = property.GetMaxLength() ?? 191;
                        property.SetColumnType($"varchar({length})");
                    }
                    else
                    {
                        var length = Math.Min(property.GetMaxLength() ?? 255, 255);
                        property.SetColumnType($"varchar({length})");
                    }
                }

                // DATETIME
                var dateTimeProperties = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(DateTime) || p.ClrType == typeof(DateTime?));
                foreach (var property in dateTimeProperties)
                {
                    property.SetColumnType("datetime");
                }

                // DATETIMEOFFSET → DATETIME
                var dateTimeOffsetProperties = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(DateTimeOffset) || p.ClrType == typeof(DateTimeOffset?));
                foreach (var property in dateTimeOffsetProperties)
                {
                    property.SetColumnType("datetime");
                }

                // BOOL → TINYINT(1)
                var boolProperties = entity.GetProperties()
                    .Where(p => p.ClrType == typeof(bool));
                foreach (var property in boolProperties)
                {
                    property.SetColumnType("tinyint(1)");
                }
            }

            // --- IDENTITY TABLOLARI ---

            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.ToTable("AdminUsers");

                entity.Property(e => e.Id).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.UserName).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.NormalizedUserName).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Email).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.NormalizedEmail).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.PhoneNumber).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.PasswordHash).HasColumnType("text");
                entity.Property(e => e.SecurityStamp).HasColumnType("text");
                entity.Property(e => e.ConcurrencyStamp).HasColumnType("text");
                entity.Property(e => e.FirstName).HasMaxLength(100).HasColumnType("varchar(100)");
                entity.Property(e => e.LastName).HasMaxLength(100).HasColumnType("varchar(100)");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.LastLoginAt).HasColumnType("datetime");
                entity.Property(e => e.IsActive).HasColumnType("tinyint(1)");
                entity.Property(e => e.EmailConfirmed).HasColumnType("tinyint(1)");
                entity.Property(e => e.PhoneNumberConfirmed).HasColumnType("tinyint(1)");
                entity.Property(e => e.TwoFactorEnabled).HasColumnType("tinyint(1)");
                entity.Property(e => e.LockoutEnabled).HasColumnType("tinyint(1)");
                entity.Property(e => e.LockoutEnd).HasColumnType("datetime");
                entity.Property(e => e.AccessFailedCount).HasColumnType("int");

                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<IdentityRole>(entity =>
            {
                entity.ToTable("AspNetRoles");
                entity.Property(e => e.Id).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Name).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.NormalizedName).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.ConcurrencyStamp).HasColumnType("text");
            });

            modelBuilder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("AspNetUserRoles");
                entity.Property(e => e.UserId).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.RoleId).HasMaxLength(191).HasColumnType("varchar(191)");
            });

            modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("AspNetUserClaims");
                entity.Property(e => e.UserId).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.ClaimType).HasColumnType("text");
                entity.Property(e => e.ClaimValue).HasColumnType("text");
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("AspNetUserLogins");
                entity.Property(e => e.LoginProvider).HasMaxLength(128).HasColumnType("varchar(128)");
                entity.Property(e => e.ProviderKey).HasMaxLength(128).HasColumnType("varchar(128)");
                entity.Property(e => e.ProviderDisplayName).HasColumnType("text");
                entity.Property(e => e.UserId).HasMaxLength(191).HasColumnType("varchar(191)");
            });

            modelBuilder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("AspNetUserTokens");
                entity.Property(e => e.UserId).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.LoginProvider).HasMaxLength(128).HasColumnType("varchar(128)");
                entity.Property(e => e.Name).HasMaxLength(128).HasColumnType("varchar(128)");
                entity.Property(e => e.Value).HasColumnType("text");
            });

            modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("AspNetRoleClaims");
                entity.Property(e => e.RoleId).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.ClaimType).HasColumnType("text");
                entity.Property(e => e.ClaimValue).HasColumnType("text");
            });

            // --- UYGULAMA TABLOLARI ---

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");
                entity.Property(e => e.Name).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Slug).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Description).HasColumnType("text");
                entity.Property(e => e.IsActive).HasColumnType("tinyint(1)");
                entity.HasIndex(c => c.Name).IsUnique();
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<SubCategory>(entity =>
            {
                entity.ToTable("SubCategories");
                entity.Property(e => e.Name).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Slug).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.Description).HasColumnType("text");
                entity.Property(e => e.IsActive).HasColumnType("tinyint(1)");
                entity.HasIndex(sc => new { sc.CategoryId, sc.Name }).IsUnique();
                entity.HasIndex(sc => sc.Slug).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.Property(e => e.Name).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.ShortDescription).HasColumnType("text");
                entity.Property(e => e.Description).HasColumnType("text");
                entity.Property(e => e.ProductCode).HasMaxLength(100).HasColumnType("varchar(100)");
                entity.Property(e => e.IsActive).HasColumnType("tinyint(1)");
                entity.Property(e => e.IsFeatured).HasColumnType("tinyint(1)");
            });

            modelBuilder.Entity<ProductImage>(entity =>
            {
                entity.ToTable("ProductImages");
                entity.Property(e => e.FilePath).HasMaxLength(255).HasColumnType("varchar(255)");
                entity.Property(e => e.AltText).HasMaxLength(191).HasColumnType("varchar(191)");
                entity.Property(e => e.IsPrimary).HasColumnType("tinyint(1)");
            });

            // --- İLİŞKİLER ---

            modelBuilder.Entity<SubCategory>()
                .HasOne(sc => sc.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.SubCategory)
                .WithMany(sc => sc.Products)
                .HasForeignKey(p => p.SubCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}