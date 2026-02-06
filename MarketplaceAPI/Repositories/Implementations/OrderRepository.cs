using Microsoft.EntityFrameworkCore;
using MarketplaceAPI.Data;
using MarketplaceAPI.Models;
using MarketplaceAPI.Repositories.Interfaces;

namespace MarketplaceAPI.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetOrdersByBuyerAsync(int buyerId)
        {
            return await _dbSet
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(pv => pv.Product)
                .Include(o => o.OrderStatuses)
                .Where(o => o.BuyerId == buyerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.Buyer)
                .ThenInclude(b => b.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.ProductVariant)
                .ThenInclude(pv => pv.Product)
                .Include(o => o.OrderStatuses)
                .Include(o => o.Payments)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<string> GenerateOrderNumberAsync()
        {
            var lastOrder = await _dbSet
                .OrderByDescending(o => o.OrderId)
                .FirstOrDefaultAsync();

            var orderCount = lastOrder != null ? lastOrder.OrderId + 1 : 1;
            return $"ORD{DateTime.UtcNow:yyyyMMdd}{orderCount:D6}";
        }
    }
}