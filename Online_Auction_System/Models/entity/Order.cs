using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Auction_System.Models.entity
{
    [Table("Oders")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("Buyer")]
        public int BuyerId { get; set; }

        public decimal FinalPrice { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public string Status { get; set; } 

        public Product Product { get; set; }
        public Account Buyer { get; set; }
    }
}
