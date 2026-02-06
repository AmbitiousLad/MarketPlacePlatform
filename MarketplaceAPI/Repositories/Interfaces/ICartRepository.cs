using MarketplaceAPI.Models;

namespace MarketplaceAPI.Repositories.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetCartByBuyerIdAsync(int buyerId);
        Task<Cart?> GetCartWithItemsAsync(int buyerId);
        Task<CartItem?> GetCartItemAsync(int cartId, int variantId);
    }
}