using AuctionManagementSystemAPI.DTO;
using AuctionManagementSystemAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionManagementSystemAPI.Controllers
{
    

    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AuctionDbContext _context;

        public UserController(AuctionDbContext context)
        {
            _context = context;
        }

        [HttpPost("placeBid/{auctionId}")]
        public async Task<IActionResult> PlaceBid(long auctionId, [FromBody] PlaceBidDto model)
        {
            var auction = await _context.Auctions
                .FirstOrDefaultAsync(a => a.AuctionID == auctionId);

            if (auction == null)
                return NotFound("Auction not found");

            if (auction.Status != "Open")
                return BadRequest("Auction is closed.");

            // Already bid?
            bool alreadyBid = await _context.Bids
                .AnyAsync(b => b.AuctionID == auctionId && b.BidderID == model.BidderID);

            if (alreadyBid)
                return BadRequest("You already placed a bid for this auction.");

            // Determine minimum bid
            decimal current = (decimal)auction.CurrentPrice;
            decimal reserve = (decimal)auction.ReservePrice;
            decimal minBid = Math.Max(current, reserve) + 1;

            if (model.BidAmount < minBid)
                return BadRequest($"Your bid must be greater than ₹{minBid:N0}");

            // Add bid
            var bid = new Bid
            {
                AuctionID = auctionId,
                BidAmount =(double) model.BidAmount,
                BidderID = model.BidderID,
                BidTime = DateTime.UtcNow,
                BidStatus = "PENDING"
            };

            _context.Bids.Add(bid);

            // Update auction current price
            auction.CurrentPrice = (double)model.BidAmount;

            await _context.SaveChangesAsync();

            return Ok("Bid placed successfully!");
        }



        [HttpGet("winner/{auctionId}")]
        public async Task<IActionResult> GetWinner(long auctionId)
        {
            var auction = await _context.Auctions
                .Include(a => a.HighestBidder)  // ensure relationship
                .FirstOrDefaultAsync(a => a.AuctionID == auctionId);

            if (auction == null)
                return NotFound("Auction not found");

            if (auction.Status != "Closed")
                return BadRequest("Auction is still open or has no winner yet.");

            var winner = await _context.Users
                .FirstOrDefaultAsync(u => u.UserID == auction.HighestBidderID);

            if (winner == null)
                return Ok("No bids placed.");

            return Ok(new
            {
                WinnerName = winner.Username,
                Email = winner.Email,
                Contact = winner.ContactNumber,
                WinningBid = auction.CurrentPrice
            });
        }

        [HttpGet("my-bids/{userId}")]
        public async Task<IActionResult> GetUserBids(long userId)
        {
            var bids = await _context.Bids
                .Where(b => b.BidderID == userId)
                .Select(b => new {
                    b.BidID,
                    b.AuctionID,
                    b.BidAmount,
                    b.BidTime
                })
                .ToListAsync();

            return Ok(bids);
        }

    }
}
