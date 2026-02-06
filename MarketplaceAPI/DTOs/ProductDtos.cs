using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.DTOs
{
    // Create Product DTO
    public class CreateProductDto
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal BasePrice { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public string? SKU { get; set; }
    }

    // Update Product DTO
    public class UpdateProductDto
    {
        public string? ProductName { get; set; }
        public string? Description { get; set; }
        public decimal? BasePrice { get; set; }
        public int? CategoryId { get; set; }
        public string? SKU { get; set; }
        public bool? IsActive { get; set; }
    }

    // Product Response DTO
    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SellerName { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}