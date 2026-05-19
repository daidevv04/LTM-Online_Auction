namespace AuctionClient.Models
{
    public class AuctionRoom
    {
        // Mã phòng
        public int Id { get; set; }
        // Tên phòng
        public string Name { get; set; } = string.Empty;
        // Danh sách sản phẩm
        public List<Product> Products { get; set; } = new();
        // Danh sách người tham gia
        public List<string> Participants { get; set; } = new();
        // Trạng thái hoạt động
        public bool IsActive { get; set; } = true;
        // Thời gian tạo phòng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
