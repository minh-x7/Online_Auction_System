using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Online_Auction_System.Models.entity
{
    [Table("Bids")]
    public class Bid
    {
        [Key]
        public int BidId { get; set; }

        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [ForeignKey("Bidder")]
        public int BidderId { get; set; }

        public decimal BidAmount { get; set; }
        public DateTime BidTime { get; set; } = DateTime.Now;

        public Product Product { get; set; }
        public Account Bidder { get; set; }
    }
}
