using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;
using ArmelTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArmelTrade.Infrastructure.Repositories
{
    /// <summary>
    /// Ürün Görseli Repository Implementasyonu - Domain odaklý veri eriþimi
    /// DDD Best Practices ve Ubiquitous Language uyumlu
    /// </summary>
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly ArmelTradeDbContext _context;

        public ProductImageRepository(ArmelTradeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .OrderBy(pi => pi.DisplayOrder)
                .ThenBy(pi => pi.Id)
                .ToListAsync();
        }

        public async Task<ProductImage?> GetByIdAsync(int id)
        {
            return await _context.ProductImages
                .Include(pi => pi.Product)
                .FirstOrDefaultAsync(pi => pi.Id == id);
        }

        public async Task<ProductImage?> GetPrimaryByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId && pi.IsPrimary)
                .OrderBy(pi => pi.DisplayOrder)
                .FirstOrDefaultAsync();
        }

        public async Task<int> AddAsync(ProductImage productImage)
        {
            _context.ProductImages.Add(productImage);
            await _context.SaveChangesAsync();
            return productImage.Id;
        }

        public async Task<bool> UpdateAsync(ProductImage productImage)
        {
            _context.Entry(productImage).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(productImage.Id))
                    return false;
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var productImage = await _context.ProductImages.FindAsync(id);
            if (productImage == null)
                return false;

            _context.ProductImages.Remove(productImage);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ProductImages.AnyAsync(pi => pi.Id == id);
        }

        public async Task<int> GetCountByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .CountAsync(pi => pi.ProductId == productId);
        }

        public async Task<bool> UnsetAllPrimaryImagesForProductAsync(int productId)
        {
            var images = await _context.ProductImages
                .Where(pi => pi.ProductId == productId && pi.IsPrimary)
                .ToListAsync();

            foreach (var image in images)
            {
                image.IsPrimary = false;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
