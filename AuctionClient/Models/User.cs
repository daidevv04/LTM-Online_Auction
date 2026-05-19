namespace AuctionClient.Models
{
    public class User
    {
        // Tên người dùng
        public string Username { get; set; } = string.Empty;
        // Địa chỉ IP
        public string IpAddress { get; set; } = string.Empty;
        // Thời gian kết nối
        public DateTime ConnectedAt { get; set; } = DateTime.Now;
        // Trạng thái online
        public bool IsOnline { get; set; } = true;
    }
}
