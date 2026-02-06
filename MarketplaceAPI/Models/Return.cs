using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarketplaceAPI.Models
{
    public class Return
    {
        [Key]
        public int ReturnId { get; set; }

        public int OrderId { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ReturnStatus { get; set; } = "Requested"; // Requested, Approved, Rejected, Completed

        [Column(TypeName = "decimal(18,2)")]
        public decimal RefundAmount { get; set; }

        public DateTime RequestDate { get; set; } 

        public DateTime? ApprovedDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        [MaxLength(500)]
        public string? Comments { get; set; }

        // Navigation properties
        public Order Order { get; set; } = null!;
    }
}