using System.ComponentModel.DataAnnotations;

namespace MarketplaceAPI.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } 

        // Navigation properties
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}