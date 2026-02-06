using MarketplaceAPI.Models;

namespace MarketplaceAPI.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByBuyerAsync(int buyerId);
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<string> GenerateOrderNumberAsync();
    }
}