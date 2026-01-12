namespace AuctionManagementSystemAPI.DTO
{
    public class CreateAuctionDto
    {
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public decimal StartPrice { get; set; }
        public decimal ReservePrice { get; set; }
    }
}
