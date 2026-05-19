namespace AuctionServer.Models
{
    /// Trạng thái của sản phẩm trong hệ thống đấu giá
    public enum ProductStatus
    {
        /// Chờ đấu giá - có thể sửa/xóa
        Pending = 0,

        /// Đang đấu giá - không thể sửa
        Active = 1,

        /// Đã kết thúc đấu giá
        Ended = 2
    }

    /// Lớp đại diện cho một sản phẩm trong phiên đấu giá
    public class Product
    {
        /// Mã sản phẩm
        public int Id { get; set; }

        /// Tên sản phẩm
        public string Name { get; set; } = string.Empty;

        /// Mô tả sản phẩm
        public string Description { get; set; } = string.Empty;

        /// Giá khởi điểm (VND)
        public decimal StartingPrice { get; set; }

        /// Giá hiện tại (VND)
        public decimal CurrentPrice { get; set; }

        /// Người đang giữ giá cao nhất
        public string HighestBidder { get; set; } = "Chưa có";

        /// Trạng thái sản phẩm: Pending / Active / Ended
        public int Status { get; set; } = (int)ProductStatus.Pending;

        /// Thời gian còn lại (giây)
        public int RemainingSeconds { get; set; }

        /// Tổng thời gian đấu giá ban đầu (giây)
        public int TotalDurationSeconds { get; set; }

        /// Số lượt đặt giá
        public int BidCount { get; set; } = 0;

        /// Thứ tự trong danh sách đấu giá
        public int Order { get; set; }

        // Helper property (không serialize qua JSON, chỉ dùng server-side)
        public bool IsActive => Status == (int)ProductStatus.Active;
        public bool IsPending => Status == (int)ProductStatus.Pending;
        public bool IsEnded => Status == (int)ProductStatus.Ended;
    }
}
