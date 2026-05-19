namespace AuctionServer.Models
{
    /// Lớp đại diện cho một phòng đấu giá chứa nhiều sản phẩm
    public class AuctionRoom
    {
        ///Mã phòng
        public int Id { get; set; }

        /// Tên phòng đấu giá
        public string Name { get; set; } = string.Empty;

        /// Danh sách sản phẩm trong phòng
        public List<Product> Products { get; set; } = new();

        /// Danh sách người tham gia
        public List<string> Participants { get; set; } = new();

        /// Trạng thái hoạt động
        public bool IsActive { get; set; } = true;

        /// Thời gian tạo phòng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
