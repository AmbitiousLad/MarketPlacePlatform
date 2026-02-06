using Microsoft.EntityFrameworkCore;
using MarketplaceAPI.Data;
using MarketplaceAPI.Models;
using MarketplaceAPI.Repositories.Interfaces;

namespace MarketplaceAPI.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .ThenInclude(s => s.User)
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsBySellerAsync(int sellerId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .ThenInclude(s => s.User)
                .Where(p => p.SellerId == sellerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .ThenInclude(s => s.User)
                .Where(p => p.IsActive &&
                    (p.ProductName.Contains(searchTerm) ||
                     p.Description!.Contains(searchTerm)))
                .ToListAsync();
        }

        public async Task<Product?> GetProductWithDetailsAsync(int productId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .ThenInclude(s => s.User)
                .Include(p => p.ProductVariants)
                .ThenInclude(pv => pv.Inventory)
                .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
                .Include(p => p.PricingRules)
                .FirstOrDefaultAsync(p => p.ProductId == productId);
        }

        public override async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .ThenInclude(s => s.User)
                .Where(p => p.IsActive)
                .ToListAsync();
        }
    }
}