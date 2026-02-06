using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class OrderStatus
    {
        [Key]
        public int StatusId { get; set; }

        public int OrderId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = string.Empty; // Pending, Processing, Shipped, Delivered, Cancelled

        [MaxLength(500)]
        public string? Comments { get; set; }

        public DateTime StatusDate { get; set; }

        // Navigation properties
        public Order Order { get; set; } = null!;
    }
}