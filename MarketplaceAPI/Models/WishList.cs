using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class WishList
    {
        [Key]
        public int WishlistId { get; set; }

        public int BuyerId { get; set; }

        public int ProductId { get; set; }

        public DateTime AddedAt { get; set; } 

        // Navigation properties
        public Buyer Buyer { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}