namespace AuctionClient.Models
{
    public class Product
    {
        // Mã sản phẩm
        public int Id { get; set; }
        // Tên sản phẩm
        public string Name { get; set; } = string.Empty;
        // Mô tả sản phẩm
        public string Description { get; set; } = string.Empty;
        // Giá khởi điểm
        public decimal StartingPrice { get; set; }
        // Giá hiện tại
        public decimal CurrentPrice { get; set; }
        // Người đặt giá cao nhất
        public string HighestBidder { get; set; } = "Chưa có";
        // 0 = Pending, 1 = Active, 2 = Ended
        public int Status { get; set; } = 0;
        // Thời gian còn lại
        public int RemainingSeconds { get; set; }
        // Tổng thời gian đấu giá
        public int TotalDurationSeconds { get; set; }
        // Số lần đặt giá
        public int BidCount { get; set; } = 0;
        // Sắp xếp
        public int Order { get; set; }
        // Kiểm tra sản phẩm đang hoạt động
        public bool IsActive => Status == 1;
        // Kiểm tra sản phẩm chưa đấu giá
        public bool IsPending => Status == 0;
        // Kiểm tra sản phẩm đã đấu giá xong
        public bool IsEnded => Status == 2;
    }
}
