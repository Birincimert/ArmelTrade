using ArmelTrade.Application.Repositories;
using ArmelTrade.Domain.Entities;
using ArmelTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ArmelTrade.Infrastructure.Repositories
{
    /// <summary>
    /// Alt Kategori Repository Implementasyonu - Domain odaklý veri eriþimi
    /// DDD Best Practices ve Ubiquitous Language uyumlu
    /// </summary>
    public class SubCategoryRepository : ISubCategoryRepository
    {
        private readonly ArmelTradeDbContext _context;

        public SubCategoryRepository(ArmelTradeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubCategory>> GetAllAsync()
        {
            return await _context.SubCategories
                .Include(sc => sc.Category)
                .OrderBy(sc => sc.Category.DisplayOrder)
                .ThenBy(sc => sc.DisplayOrder)
                .ThenBy(sc => sc.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<SubCategory>> GetActiveAsync()
        {
            return await _context.SubCategories
                .Include(sc => sc.Category)
                .Where(sc => sc.IsActive && sc.Category.IsActive)
                .OrderBy(sc => sc.Category.DisplayOrder)
                .ThenBy(sc => sc.DisplayOrder)
                .ThenBy(sc => sc.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<SubCategory>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.SubCategories
                .Where(sc => sc.CategoryId == categoryId)
                .OrderBy(sc => sc.DisplayOrder)
                .ThenBy(sc => sc.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Sadece aktif alt kategorileri kategoriye göre getir
        /// DDD: Public bounded context için navigation desteði
        /// </summary>
        public async Task<IEnumerable<SubCategory>> GetActiveByCategoryIdAsync(int categoryId)
        {
            return await _context.SubCategories
                .Where(sc => sc.CategoryId == categoryId && sc.IsActive)
                .OrderBy(sc => sc.DisplayOrder)
                .ThenBy(sc => sc.Name)
                .ToListAsync();
        }

        public async Task<SubCategory?> GetByIdAsync(int id)
        {
            return await _context.SubCategories
                .Include(sc => sc.Category)
                .FirstOrDefaultAsync(sc => sc.Id == id);
        }

        public async Task<SubCategory?> GetBySlugAsync(string slug)
        {
            return await _context.SubCategories
                .Include(sc => sc.Category)
                .FirstOrDefaultAsync(sc => sc.Slug == slug);
        }

        public async Task<SubCategory?> GetByIdWithProductsAsync(int id)
        {
            return await _context.SubCategories
                .Include(sc => sc.Category)
                .Include(sc => sc.Products)
                .FirstOrDefaultAsync(sc => sc.Id == id);
        }

        public async Task<int> AddAsync(SubCategory subCategory)
        {
            _context.SubCategories.Add(subCategory);
            await _context.SaveChangesAsync();
            return subCategory.Id;
        }

        public async Task<bool> UpdateAsync(SubCategory subCategory)
        {
            _context.Entry(subCategory).State = EntityState.Modified;
            
            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ExistsAsync(subCategory.Id))
                    return false;
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var subCategory = await _context.SubCategories.FindAsync(id);
            if (subCategory == null)
                return false;

            _context.SubCategories.Remove(subCategory);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.SubCategories.AnyAsync(sc => sc.Id == id);
        }

        public async Task<bool> NameExistsInCategoryAsync(string name, int categoryId, int? excludeId = null)
        {
            var query = _context.SubCategories
                .Where(sc => sc.Name == name && sc.CategoryId == categoryId);
            
            if (excludeId.HasValue)
                query = query.Where(sc => sc.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<bool> SlugExistsAsync(string slug, int? excludeId = null)
        {
            var query = _context.SubCategories.Where(sc => sc.Slug == slug);
            
            if (excludeId.HasValue)
                query = query.Where(sc => sc.Id != excludeId.Value);

            return await query.AnyAsync();
        }

        public async Task<int> GetProductCountAsync(int subCategoryId)
        {
            return await _context.Products
                .CountAsync(p => p.SubCategoryId == subCategoryId);
        }
    }
}
