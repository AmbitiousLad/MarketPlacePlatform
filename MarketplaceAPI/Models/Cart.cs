using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class Cart
    {
        [Key]
        public int CartId { get; set; }

        public int BuyerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Buyer Buyer { get; set; } = null!;
        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    }
}