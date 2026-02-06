using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class Buyer
    {
        [Key]
        public int BuyerId { get; set; }

        public int UserId { get; set; }

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        [MaxLength(500)]
        public string? BillingAddress { get; set; }

        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public Cart? Cart { get; set; }
        public ICollection<WishList> Wishlists { get; set; } = new List<WishList>();
    }
}