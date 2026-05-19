namespace AuctionClient.Models
{
    public class BidMessage
    {
        // Tên người đặt giá
        public string Username { get; set; } = string.Empty;
        // Mã sản phẩm
        public int ProductId { get; set; }
        // Giá đặt
        public decimal Price { get; set; }
        // Thời gian đặt giá
        public DateTime BidTime { get; set; } = DateTime.Now;
    }
}
