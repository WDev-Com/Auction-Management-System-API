using System;
using System.Collections.Generic;

namespace AuctionManagementSystemAPI.Models
{

    public class Auction
    {
        public long AuctionID { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public double StartPrice { get; set; }
        public double ReservePrice { get; set; }
        public double CurrentPrice { get; set; }
        public long? HighestBidderID { get; set; }
        public string Status { get; set; }

        public User HighestBidder { get; set; }
        public ICollection<Bid> Bids { get; set; }
    }
}
