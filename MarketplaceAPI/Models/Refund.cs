using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketplaceAPI.Models
{
    public class Refund
    {
        [Key]
        public int RefundId { get; set; }

        public int PaymentId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundAmount { get; set; }

        [Required]
        [MaxLength(50)]
        public string RefundStatus { get; set; } = "Pending"; // Pending, Approved, Completed, Rejected

        [MaxLength(500)]
        public string? Reason { get; set; }

        public DateTime RefundDate { get; set; }

        public DateTime? ProcessedDate { get; set; }

        // Navigation properties
        public Payment Payment { get; set; } = null!;
    }
}