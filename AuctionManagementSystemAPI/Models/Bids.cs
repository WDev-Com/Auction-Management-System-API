using System;
namespace AuctionManagementSystemAPI.Models
{    
    public class Bid
    {
        public long BidID { get; set; }
        public long AuctionID { get; set; }
        public long BidderID { get; set; }
        public double BidAmount { get; set; }
        public DateTime BidTime { get; set; }
        public string BidStatus { get; set; }

        public Auction Auction { get; set; }
        public User Bidder { get; set; }
    }

}
