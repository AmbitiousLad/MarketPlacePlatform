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
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepository;
        private readonly ILogger<CartController> _logger;
        private readonly ApplicationDbContext _context;

        public CartController(
            ICartRepository cartRepository,
            ILogger<CartController> logger,
            ApplicationDbContext context)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Get current user's cart
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<CartResponseDto>> GetCart()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                var cart = await _cartRepository.GetCartWithItemsAsync(buyer.BuyerId);

                if (cart == null)
                {
                    return Ok(new
                    {
                        success = true,
                        data = new CartResponseDto
                        {
                            CartId = 0,
                            Items = new List<CartItemResponseDto>(),
                            SubTotal = 0,
                            TotalItems = 0
                        }
                    });
                }

                var response = new CartResponseDto
                {
                    CartId = cart.CartId,
                    Items = cart.CartItems.Select(ci => new CartItemResponseDto
                    {
                        CartItemId = ci.CartItemId,
                        VariantId = ci.VariantId,
                        ProductName = ci.ProductVariant.Product.ProductName,
                        VariantName = ci.ProductVariant.VariantName,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.UnitPrice,
                        TotalPrice = ci.Quantity * ci.UnitPrice
                    }).ToList(),
                    SubTotal = cart.CartItems.Sum(ci => ci.Quantity * ci.UnitPrice),
                    TotalItems = cart.CartItems.Sum(ci => ci.Quantity)
                };

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching cart");
                return StatusCode(500, new { success = false, message = "Error fetching cart" });
            }
        }

        /// <summary>
        /// Add item to cart
        /// </summary>
        [HttpPost("items")]
        [ValidateModel]
        public async Task<ActionResult> AddToCart([FromBody] AddToCartDto addToCartDto)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                // Get or create cart
                var cart = await _cartRepository.GetCartByBuyerIdAsync(buyer.BuyerId);
                if (cart == null)
                {
                    cart = new Cart { BuyerId = buyer.BuyerId };
                    cart = await _cartRepository.AddAsync(cart);
                }

                // Check if variant exists
                var variant = await _context.ProductVariants
                    .Include(pv => pv.Inventory)
                    .FirstOrDefaultAsync(pv => pv.VariantId == addToCartDto.VariantId);

                if (variant == null)
                {
                    return NotFound(new { success = false, message = "Product variant not found" });
                }

                // Check inventory
                if (variant.Inventory == null || variant.Inventory.AvailableQuantity < addToCartDto.Quantity)
                {
                    return BadRequest(new { success = false, message = "Insufficient inventory" });
                }

                // Check if item already in cart
                var existingItem = await _cartRepository.GetCartItemAsync(cart.CartId, addToCartDto.VariantId);

                if (existingItem != null)
                {
                    existingItem.Quantity += addToCartDto.Quantity;
                    _context.CartItems.Update(existingItem);
                }
                else
                {
                    var cartItem = new CartItem
                    {
                        CartId = cart.CartId,
                        VariantId = addToCartDto.VariantId,
                        Quantity = addToCartDto.Quantity,
                        UnitPrice = variant.Price,
                        AddedAt = DateTime.UtcNow
                    };
                    _context.CartItems.Add(cartItem);
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Item added to cart: Buyer {BuyerId}, Variant {VariantId}",
                    buyer.BuyerId, addToCartDto.VariantId);

                return Ok(new { success = true, message = "Item added to cart" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding item to cart");
                return StatusCode(500, new { success = false, message = "Error adding item to cart" });
            }
        }

        /// <summary>
        /// Remove item from cart
        /// </summary>
        [HttpDelete("items/{cartItemId}")]
        public async Task<ActionResult> RemoveFromCart(int cartItemId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
                var buyer = await _context.Buyers.FirstOrDefaultAsync(b => b.UserId == userId);

                if (buyer == null)
                {
                    return BadRequest(new { success = false, message = "Buyer profile not found" });
                }

                var cartItem = await _context.CartItems
                    .Include(ci => ci.Cart)
                    .FirstOrDefaultAsync(ci => ci.CartItemId == cartItemId && ci.Cart.BuyerId == buyer.BuyerId);

                if (cartItem == null)
                {
                    return NotFound(new { success = false, message = "Cart item not found" });
                }

                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Item removed from cart: CartItem {CartItemId}", cartItemId);

                return Ok(new { success = true, message = "Item removed from cart" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing item from cart");
                return StatusCode(500, new { success = false, message = "Error removing item from cart" });
            }
        }
    }
}