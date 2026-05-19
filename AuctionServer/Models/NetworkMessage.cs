namespace AuctionServer.Models
{
    /// Lớp bao bọc (wrapper) cho mọi thông điệp truyền qua mạng.
    /// Type xác định loại message, Data chứa nội dung JSON.
    public class NetworkMessage
    {
        /// Loại thông điệp: connect, disconnect, bid, update,
        /// winner, server_message, chat, product_list, client_list,
        /// connect_response, bid_response, auction_end
        public string Type { get; set; } = string.Empty;

        /// Dữ liệu JSON tùy theo loại thông điệp
        public string Data { get; set; } = string.Empty;

        /// Người gửi thông điệp
        public string Sender { get; set; } = string.Empty;

        /// Thời gian gửi
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
