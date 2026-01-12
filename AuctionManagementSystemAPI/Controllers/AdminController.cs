using global::AuctionManagementSystemAPI.Models;
using global::AuctionManagementSystemAPI.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionManagementSystemAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AuctionDbContext _context;

        public AdminController(AuctionDbContext context)
        {
            _context = context;
        }

        // 1️ GET ALL AUCTIONS
        [HttpGet("auctions")]
        public async Task<IActionResult> GetAuctions()
        {
            var list = await _context.Auctions
                .Select(a => new
                {
                    a.AuctionID,
                    a.ItemName,
                    a.ItemDescription,
                    a.StartDateTime,
                    a.EndDateTime,
                    a.StartPrice,
                    a.ReservePrice,
                    a.CurrentPrice,
                    a.HighestBidderID,
                    a.Status
                })
                .ToListAsync();

            return Ok(list);
        }

        // 2 Create Auction
        [HttpPost("create")]
        public async Task<IActionResult> CreateAuction([FromBody] CreateAuctionDto model)
        {
            // Basic validation
            if (model.StartDateTime >= model.EndDateTime)
                return BadRequest("End date must be later than start date.");

            if (model.StartPrice <= 0)
                return BadRequest("Start price must be greater than 0.");

            // Create new auction
            var auction = new Auction
            {
                ItemName = model.ItemName,
                ItemDescription = model.ItemDescription,
                StartDateTime = model.StartDateTime,
                EndDateTime = model.EndDateTime,
                StartPrice = (double)model.StartPrice,
                ReservePrice = (double)model.ReservePrice,
                // defaults
                CurrentPrice = (double)model.StartPrice,
                Status = "Open",
                HighestBidderID = null
            };

            _context.Auctions.Add(auction);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Auction created successfully!",
                AuctionID = auction.AuctionID
            });
        }


        // 3 CHANGE STATUS
        [HttpPut("change-status/{id}")]
        public async Task<IActionResult> ChangeStatus(long id)
        {
            var auction = await _context.Auctions
                .FirstOrDefaultAsync(a => a.AuctionID == id);

            if (auction == null)
                return NotFound("Auction not found");

            // Circular status change: Open → Closed → Reserved → Open
            auction.Status = auction.Status switch
            {
                "Open" => "Closed",
                "Closed" => "Reserved",
                "Reserved" => "Open",
                _ => "Open"  // default if unknown status
            };

            await _context.SaveChangesAsync();

            return Ok($"Status updated to {auction.Status}");
        }



        // 4 DELETE AUCTION
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuction(int id)
        {
            var auction = await _context.Auctions
                .FirstOrDefaultAsync(a => a.AuctionID == id);

            if (auction == null)
                return NotFound("Auction not found");

            _context.Auctions.Remove(auction);
            await _context.SaveChangesAsync();

            return Ok("Auction deleted");
        }



        // 5 FINALIZE AUCTION
        [HttpPost("finalize/{id}")]
        public async Task<IActionResult> FinalizeAuction(int id)
        {
            // 1️ Find auction
            var auction = await _context.Auctions
                .Include(a => a.Bids)       // load bids for that auction
                .FirstOrDefaultAsync(a => a.AuctionID == id);

            if (auction == null)
                return NotFound("Auction not found");

            // 2️ Get all bids sorted highest -> lowest
            var bids = auction.Bids
                .OrderByDescending(b => b.BidAmount)
                .ToList();

            // 3️ No bids means cannot finalize
            if (!bids.Any())
                return BadRequest("❌ Cannot finalize auction because no bids exist.");

            // 4️ Mark ALL as LOSS
            foreach (var bid in bids)
                bid.BidStatus = "LOSS";

            // 5️ First (highest) becomes WIN
            var highestBid = bids.First();
            highestBid.BidStatus = "WIN";

            // 6️ Update Auction fields
            auction.HighestBidderID = highestBid.BidderID;
            auction.Status = "Closed";
            auction.CurrentPrice = (double)highestBid.BidAmount;   // optional, matches last price

            // 7️ Save changes
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Auction finalized successfully!",
                WinnerUserID = highestBid.BidderID,
                FinalPrice = highestBid.BidAmount
            });
        }


        // 6 VIEW HIGHEST BIDDER DETAILS
        [HttpGet("highest/{id}")]
        public async Task<IActionResult> HighestBid(int id)
        {
            var highest = await _context.Bids
                .Where(b => b.AuctionID == id)
                .OrderByDescending(b => b.BidAmount)
                .Select(b => new
                {
                    BidAmount = b.BidAmount,
                    BidderID = b.BidderID,
                    Username = b.Bidder.Username,
                    Email = b.Bidder.Email,
                    Contact = b.Bidder.ContactNumber,
                    Address = b.Bidder.Address,
                    BidStatus = b.BidStatus,
                    BidTime = b.BidTime
                })
                .FirstOrDefaultAsync();

            if (highest == null)
                return NotFound("No bids found for this auction.");

            return Ok(highest);
        }

        // 7 Update Auction
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateAuction(long id, [FromBody] UpdateAuctionDTO model)
        {
            var auction = await _context.Auctions
                .FirstOrDefaultAsync(a => a.AuctionID == id);

            if (auction == null)
                return NotFound("Auction not found");

            // Basic validation
            if (model.StartDateTime >= model.EndDateTime)
                return BadRequest("End date must be later than start date.");

            if (model.StartPrice <= 0)
                return BadRequest("Start price must be greater than 0.");

            // Update fields
            auction.ItemName = model.ItemName;
            auction.ItemDescription = model.ItemDescription;
            auction.StartDateTime = model.StartDateTime;
            auction.EndDateTime = model.EndDateTime;
            auction.StartPrice = model.StartPrice;
            auction.ReservePrice = model.ReservePrice;
            auction.CurrentPrice = model.CurrentPrice;
            auction.Status = model.Status;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Auction updated successfully!",
                AuctionID = auction.AuctionID
            });
        }

    }
}


