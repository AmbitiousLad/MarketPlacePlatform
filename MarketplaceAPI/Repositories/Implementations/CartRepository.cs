using Microsoft.EntityFrameworkCore;
using MarketplaceAPI.Data;
using MarketplaceAPI.Models;
using MarketplaceAPI.Repositories.Interfaces;

namespace MarketplaceAPI.Repositories
{
    public class CartRepository : Repository<Cart>, ICartRepository
    {
        public CartRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Cart?> GetCartByBuyerIdAsync(int buyerId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(c => c.BuyerId == buyerId);
        }

        public async Task<Cart?> GetCartWithItemsAsync(int buyerId)
        {
            return await _dbSet
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.ProductVariant)
                .ThenInclude(pv => pv.Product)
                .FirstOrDefaultAsync(c => c.BuyerId == buyerId);
        }

        public async Task<CartItem?> GetCartItemAsync(int cartId, int variantId)
        {
            return await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cartId && ci.VariantId == variantId);
        }
    }
}