using Microsoft.EntityFrameworkCore;
namespace AuctionManagementSystemAPI.Models
{   
    public class AuctionDbContext : DbContext
    {
        public AuctionDbContext(DbContextOptions<AuctionDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Auction> Auctions { get; set; }
        public DbSet<Bid> Bids { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User -> Bids (1 to many)
            modelBuilder.Entity<Bid>()
                .HasOne(b => b.Bidder)
                .WithMany(u => u.Bids)
                .HasForeignKey(b => b.BidderID)
                .OnDelete(DeleteBehavior.Restrict);

            // Auction -> Bids (1 to many)
            modelBuilder.Entity<Bid>()
                 .ToTable(tb =>
                 {
                     tb.HasTrigger("TRG_UpdateAuctionOnBid");
                     tb.HasTrigger("TRG_UpdateAuctionOnBidDelete");
                 })
                .HasOne(b => b.Auction)
                .WithMany(a => a.Bids)
                .HasForeignKey(b => b.AuctionID);

            // Auction -> Highest Bidder (optional relation)
            modelBuilder.Entity<Auction>()
                .HasOne(a => a.HighestBidder)
                .WithMany()
                .HasForeignKey(a => a.HighestBidderID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
