using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        public int VariantId { get; set; }

        public int AvailableQuantity { get; set; }

        public int ReservedQuantity { get; set; }

        public int ReorderLevel { get; set; } = 10;

        public DateTime LastUpdated { get; set; } 

        // Navigation properties
        public ProductVariant ProductVariant { get; set; } = null!;
    }
}