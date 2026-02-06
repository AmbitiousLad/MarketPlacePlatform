using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketplaceAPI.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        public int BuyerId { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingAmount { get; set; }

        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? BillingAddress { get; set; }

        public DateTime OrderDate { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Buyer Buyer { get; set; } = null!;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<OrderStatus> OrderStatuses { get; set; } = new List<OrderStatus>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public Return? Return { get; set; }
    }
}