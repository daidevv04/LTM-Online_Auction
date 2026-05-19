namespace AuctionClient.Models
{
    public class NetworkMessage
    {
        // Loại tin nhắn
        public string Type { get; set; } = string.Empty;
        // Dữ liệu tin nhắn
        public string Data { get; set; } = string.Empty;
        // Người gửi
        public string Sender { get; set; } = string.Empty;
        // Thời gian gửi
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
