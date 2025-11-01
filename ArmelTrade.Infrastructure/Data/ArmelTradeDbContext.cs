using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ArmelTrade.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArmelTrade.Infrastructure.Data
{
    public class ArmelTradeDbContext : IdentityDbContext<AdminUser>
    {
        // Temel constructor
        public ArmelTradeDbContext(DbContextOptions<ArmelTradeDbContext> options)
            : base(options)
        {
        }

        // DBSet'ler, veritabanı tablolarımızı temsil eder
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }


        // İlişkileri ve kısıtlamaları yapılandırmak için (opsiyonel ama profesyonel)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Identity tablolarını özelleştir
            modelBuilder.Entity<AdminUser>(entity =>
            {
                entity.ToTable("AdminUsers");
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Kategori isminin benzersiz olması
            modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.Slug).IsUnique();

            // Alt Kategori isminin aynı kategori içinde benzersiz olması
            modelBuilder.Entity<SubCategory>()
                .HasIndex(sc => new { sc.CategoryId, sc.Name })
                .IsUnique();
            modelBuilder.Entity<SubCategory>()
                .HasIndex(sc => sc.Slug)
                .IsUnique();

            // Category ve SubCategory arasındaki ilişki
            modelBuilder.Entity<SubCategory>()
                .HasOne(sc => sc.Category)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(sc => sc.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product ve Category arasındaki ilişki
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product ve SubCategory arasındaki ilişki
            modelBuilder.Entity<Product>()
                .HasOne(p => p.SubCategory)
                .WithMany(sc => sc.Products)
                .HasForeignKey(p => p.SubCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            // ProductImage ve Product arasındaki ilişki
            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}