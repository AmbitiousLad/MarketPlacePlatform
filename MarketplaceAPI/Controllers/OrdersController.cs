using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using MarketplaceAPI.DTOs;
using MarketplaceAPI.Models;
using MarketplaceAPI.Repositories.Interfaces;
using MarketplaceAPI.Filters;
using MarketplaceAPI.Data;

namespace MarketplaceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Buyer")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        private readonly ILogger<OrdersController> _logger;
        private readonly ApplicationDbContext _context;

        public OrdersController(
            IOrderRepository orderRepository,
            ICartRepository cartRepository,
            ILogger<OrdersController> logger,
            ApplicationDbContext context)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Get all orders for current user
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetOrders()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                var orders = await _orderRepository.GetOrdersByBuyerAsync(buyer.BuyerId);

                var response = orders.Select(o => new OrderResponseDto
                {
                    OrderId = o.OrderId,
                    OrderNumber = o.OrderNumber,
                    TotalAmount = o.TotalAmount,
                    TaxAmount = o.TaxAmount,
                    ShippingAmount = o.ShippingAmount,
                    ShippingAddress = o.ShippingAddress,
                    BillingAddress = o.BillingAddress,
                    OrderDate = o.OrderDate,
                    CurrentStatus = o.OrderStatuses.OrderByDescending(os => os.StatusDate).FirstOrDefault()?.Status ?? "Pending",
                    Items = o.OrderItems.Select(oi => new OrderItemResponseDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductName = oi.ProductVariant.Product.ProductName,
                        VariantName = oi.ProductVariant.VariantName,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        TotalPrice = oi.TotalPrice
                    }).ToList()
                }).ToList();

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching orders");
                return StatusCode(500, new { success = false, message = "Error fetching orders" });
            }
        }

        /// <summary>
        /// Get order by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderResponseDto>> GetOrder(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                var order = await _orderRepository.GetOrderWithDetailsAsync(id);

                if (order == null || order.BuyerId != buyer.BuyerId)
                {
                    return NotFound(new { success = false, message = "Order not found" });
                }

                var response = new OrderResponseDto
                {
                    OrderId = order.OrderId,
                    OrderNumber = order.OrderNumber,
                    TotalAmount = order.TotalAmount,
                    TaxAmount = order.TaxAmount,
                    ShippingAmount = order.ShippingAmount,
                    ShippingAddress = order.ShippingAddress,
                    BillingAddress = order.BillingAddress,
                    OrderDate = order.OrderDate,
                    CurrentStatus = order.OrderStatuses.OrderByDescending(os => os.StatusDate).FirstOrDefault()?.Status ?? "Pending",
                    Items = order.OrderItems.Select(oi => new OrderItemResponseDto
                    {
                        OrderItemId = oi.OrderItemId,
                        ProductName = oi.ProductVariant.Product.ProductName,
                        VariantName = oi.ProductVariant.VariantName,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice,
                        TotalPrice = oi.TotalPrice
                    }).ToList()
                };

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching order {OrderId}", id);
                return StatusCode(500, new { success = false, message = "Error fetching order" });
            }
        }

        /// <summary>
        /// Create order from cart
        /// </summary>
        
        [HttpPost]
        [ValidateModel]
        public async Task<ActionResult<OrderResponseDto>> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                // Get cart with items
                var cart = await _cartRepository.GetCartWithItemsAsync(buyer.BuyerId);

                if (cart == null || !cart.CartItems.Any())
                {
                    return BadRequest(new { success = false, message = "Cart is empty" });
                }

                // Calculate totals
                decimal subtotal = cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice);
                decimal taxAmount = subtotal * 0.1m;
                decimal shippingAmount = 10.00m;
                decimal totalAmount = subtotal + taxAmount + shippingAmount;

                // Generate order number
                var orderNumber = await _orderRepository.GenerateOrderNumberAsync();

                // Create order
                var order = new Order
                {
                    BuyerId = buyer.BuyerId,
                    OrderNumber = orderNumber,
                    TotalAmount = totalAmount,
                    TaxAmount = taxAmount,
                    ShippingAmount = shippingAmount,
                    ShippingAddress = orderDto.ShippingAddress,
                    BillingAddress = orderDto.BillingAddress ?? orderDto.ShippingAddress,
                    OrderDate = DateTime.UtcNow
                };

                var createdOrder = await _orderRepository.AddAsync(order);

                // Create order items
                foreach (var cartItem in cart.CartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = createdOrder.OrderId,
                        VariantId = cartItem.VariantId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.UnitPrice,
                        TotalPrice = cartItem.Quantity * cartItem.UnitPrice
                    };

                    _context.OrderItems.Add(orderItem);

                    var inventory = await _context.Inventories
                        .FirstOrDefaultAsync(i => i.VariantId == cartItem.VariantId);

                    if (inventory != null)
                    {
                        inventory.AvailableQuantity -= cartItem.Quantity;
                        inventory.LastUpdated = DateTime.UtcNow;
                    }
                }

                // Add initial status
                _context.OrderStatuses.Add(new OrderStatus
                {
                    OrderId = createdOrder.OrderId,
                    Status = "Pending",
                    Comments = "Order placed successfully",
                    StatusDate = DateTime.UtcNow
                });

                // Clear cart
                _context.CartItems.RemoveRange(cart.CartItems);

                await _context.SaveChangesAsync();

                _logger.LogInformation("Order created: {OrderNumber} for Buyer {BuyerId}",
                    orderNumber, buyer.BuyerId);

                // ✅ MAP TO DTO (IMPORTANT FIX)
                var responseDto = new OrderResponseDto
                {
                    OrderId = createdOrder.OrderId,
                    OrderNumber = createdOrder.OrderNumber,
                    TotalAmount = createdOrder.TotalAmount,
                    TaxAmount = createdOrder.TaxAmount,
                    ShippingAmount = createdOrder.ShippingAmount,
                    ShippingAddress = createdOrder.ShippingAddress,
                    BillingAddress = createdOrder.BillingAddress,
                    OrderDate = createdOrder.OrderDate,
                    CurrentStatus = "Pending",
                    Items = cart.CartItems.Select(ci => new OrderItemResponseDto
                    {
                        ProductName = ci.ProductVariant.Product.ProductName,
                        VariantName = ci.ProductVariant.VariantName,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.UnitPrice,
                        TotalPrice = ci.Quantity * ci.UnitPrice
                    }).ToList()
                };

                return CreatedAtAction(
                    nameof(GetOrder),
                    new { id = createdOrder.OrderId },
                    new
                    {
                        success = true,
                        message = "Order placed successfully",
                        data = responseDto
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                return StatusCode(500, new { success = false, message = "Error creating order" });
            }
        }

    }
}