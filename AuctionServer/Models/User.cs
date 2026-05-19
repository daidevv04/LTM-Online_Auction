namespace AuctionServer.Models
{
    /// Lớp đại diện cho một người dùng (client) kết nối đến server
    public class User
    {
        /// Tên đăng nhập của người dùng
        public string Username { get; set; } = string.Empty;

        /// Địa chỉ IP của client
        public string IpAddress { get; set; } = string.Empty;

        /// Thời điểm kết nối
        public DateTime ConnectedAt { get; set; } = DateTime.Now;

        /// Trạng thái online
        public bool IsOnline { get; set; } = true;
    }
}
