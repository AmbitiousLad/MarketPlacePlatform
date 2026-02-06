using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class Seller
    {
        [Key]
        public int SellerId { get; set; }

        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? BusinessDescription { get; set; }

        [MaxLength(100)]
        public string? TaxId { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public bool IsVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}