//using Microsoft.EntityFrameworkCore;
//using Online_Auction_System.Models.entity;
//using System.Security.Cryptography;

//namespace Online_Auction_System.Models.DatabaseConnext
//{
//    public class DatabaseConnextOnline : DbContext
//    {
//        public DatabaseConnextOnline(DbContextOptions<DatabaseConnextOnline> options) : base(options) { }

//        public DbSet<Account> Users { get; set; }
//        public DbSet<Category> Categories { get; set; }
//        public DbSet<Product> Products { get; set; }
//        public DbSet<Bid> Bids { get; set; }
//        public DbSet<Order> Orders { get; set; }
//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<Bid>()
//                .HasOne(b => b.Product)
//                .WithMany(p => p.Bids)
//                .HasForeignKey(b => b.ProductId)
//                .OnDelete(DeleteBehavior.Restrict); 
//        }

//    }
//}
using Microsoft.EntityFrameworkCore;
using Online_Auction_System.Models.entity;

namespace Online_Auction_System.Models.DatabaseConnext
{
    public class DatabaseConnextOnline : DbContext
    {
        public DatabaseConnextOnline(DbContextOptions<DatabaseConnextOnline> options) : base(options) { }

        public DbSet<Account> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Bid> Bids { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ❌ Ngăn cascade delete cho các quan hệ vòng lặp
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Product)
                .WithMany(p => p.Bids)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Product)
                .WithMany(p => p.Orders)
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany(a => a.Products)
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Buyer)
                .WithMany(a => a.Orders)
                .HasForeignKey(o => o.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Bidder)
                .WithMany(a => a.Bids)
                .HasForeignKey(b => b.BidderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
