namespace AuctionManagementSystemAPI.DTO
{
    public class UpdateAuctionDTO
    {
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public double StartPrice { get; set; }
        public double ReservePrice { get; set; }
        public double CurrentPrice { get; set; }
        public string Status { get; set; }
    }
}
