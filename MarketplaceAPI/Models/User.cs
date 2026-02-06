using Microsoft.AspNetCore.Mvc.ViewEngines;
using System;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace MarketplaceAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } 

        public DateTime? UpdatedAt { get; set; }

        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public Seller? Seller { get; set; }
        public Buyer? Buyer { get; set; }
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}