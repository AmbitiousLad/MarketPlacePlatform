using Microsoft.AspNetCore.Mvc.ViewEngines;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketplaceAPI.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        public int SellerId { get; set; }

        public int CategoryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [MaxLength(50)]
        public string? SKU { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Seller Seller { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<PricingRule> PricingRules { get; set; } = new List<PricingRule>();
        public ICollection<WishList> Wishlists { get; set; } = new List<WishList>();
    }
}