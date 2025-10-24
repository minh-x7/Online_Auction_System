using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace Online_Auction_System.Models.entity
{
    [Table("Accounts")]
    public class Account
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Product> Products { get; set; }
        public ICollection<Bid> Bids { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}

