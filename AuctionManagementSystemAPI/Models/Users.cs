using System;
using System.Collections.Generic;
using System.Security.Cryptography;
namespace AuctionManagementSystemAPI.Models
{
    public class User
    {
        public long UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Role { get; set; }
        public double? Rating { get; set; }
        public double? AccountBalance { get; set; }
        public string UserStatus { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Bid> Bids { get; set; }
    }
}
