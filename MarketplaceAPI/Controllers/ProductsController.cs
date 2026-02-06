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
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductsController> _logger;
        private readonly ApplicationDbContext _context;

        public ProductsController(
            IProductRepository productRepository,
            ILogger<ProductsController> logger,
            ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _logger = logger;
            _context = context;
        }

        // =========================
        // GET ALL PRODUCTS
        // =========================
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAllProducts()
        {
            try
            {
                var products = await _productRepository.GetAllAsync();

                var response = products.Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    CategoryName = p.Category?.CategoryName ?? "",
                    SellerName = p.Seller?.BusinessName ?? "",
                    SKU = p.SKU,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    AverageRating = p.Reviews.Any()
                        ? p.Reviews.Average(r => r.Rating)
                        : 0,
                    ReviewCount = p.Reviews.Count
                }).ToList();

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products");
                return StatusCode(500,
                    new { success = false, message = "Error fetching products" });
            }
        }

        // =========================
        // GET PRODUCT BY ID
        // =========================
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ProductResponseDto>> GetProduct(int id)
        {
            try
            {
                var product = await _productRepository
                    .GetProductWithDetailsAsync(id);

                if (product == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Product not found"
                    });
                }

                var response = new ProductResponseDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Description = product.Description,
                    BasePrice = product.BasePrice,
                    CategoryName = product.Category?.CategoryName ?? "",
                    SellerName = product.Seller?.BusinessName ?? "",
                    SKU = product.SKU,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt,
                    AverageRating = product.Reviews.Any()
                        ? product.Reviews.Average(r => r.Rating)
                        : 0,
                    ReviewCount = product.Reviews.Count
                };

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching product {ProductId}", id);
                return StatusCode(500,
                    new { success = false, message = "Error fetching product" });
            }
        }

        // =========================
        // CREATE PRODUCT
        // =========================
        [HttpPost]
        [Authorize(Roles = "Seller")]
        [ValidateModel]
        public async Task<ActionResult<ProductResponseDto>> CreateProduct(
            [FromBody] CreateProductDto productDto)
        {
            try
            {
                var userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)?.Value!
                );

                var seller = await _context.Sellers
                    .FirstOrDefaultAsync(s => s.UserId == userId);

                if (seller == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Seller profile not found"
                    });
                }

                var product = new Product
                {
                    SellerId = seller.SellerId,
                    ProductName = productDto.ProductName,
                    Description = productDto.Description,
                    BasePrice = productDto.BasePrice,
                    CategoryId = productDto.CategoryId,
                    SKU = productDto.SKU,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var createdProduct =
                    await _productRepository.AddAsync(product);

                await _context.Entry(createdProduct)
                    .Reference(p => p.Category)
                    .LoadAsync();

                var responseDto = new ProductResponseDto
                {
                    ProductId = createdProduct.ProductId,
                    ProductName = createdProduct.ProductName,
                    Description = createdProduct.Description,
                    BasePrice = createdProduct.BasePrice,
                    CategoryName = createdProduct.Category?.CategoryName ?? "",
                    SellerName = seller.BusinessName,
                    SKU = createdProduct.SKU,
                    IsActive = createdProduct.IsActive,
                    CreatedAt = createdProduct.CreatedAt,
                    AverageRating = 0,
                    ReviewCount = 0
                };

                return CreatedAtAction(
                    nameof(GetProduct),
                    new { id = createdProduct.ProductId },
                    new
                    {
                        success = true,
                        message = "Product created successfully",
                        data = responseDto
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500,
                    new { success = false, message = "Error creating product" });
            }
        }

        // =========================
        // SEARCH PRODUCTS
        // =========================
        [HttpGet("search")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> SearchProducts(
            [FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Search query is required"
                    });
                }

                var products =
                    await _productRepository.SearchProductsAsync(query);

                var response = products.Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description,
                    BasePrice = p.BasePrice,
                    CategoryName = p.Category?.CategoryName ?? "",
                    SellerName = p.Seller?.BusinessName ?? "",
                    SKU = p.SKU,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    AverageRating = p.Reviews.Any()
                        ? p.Reviews.Average(r => r.Rating)
                        : 0,
                    ReviewCount = p.Reviews.Count
                }).ToList();

                return Ok(new { success = true, data = response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return StatusCode(500,
                    new { success = false, message = "Error searching products" });
            }
        }
    }
}
