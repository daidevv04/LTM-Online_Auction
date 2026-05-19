namespace AuctionServer.Models
{
    /// Lớp chứa thông tin khi client gửi lệnh đặt giá
    public class BidMessage
    {
        /// Tên người đặt giá
        public string Username { get; set; } = string.Empty;

        /// Mã sản phẩm đặt giá
        public int ProductId { get; set; }

        /// Giá đặt (VND)
        public decimal Price { get; set; }

        /// Thời gian đặt giá
        public DateTime BidTime { get; set; } = DateTime.Now;
    }
}
