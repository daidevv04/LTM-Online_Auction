using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using AuctionServer.Models;

namespace AuctionServer.Helpers
{
    /// Lớp tiện ích xử lý gửi/nhận message qua TCP với length-prefix framing
    public static class NetworkHelper
    {
        /// Gửi một NetworkMessage qua NetworkStream.
        /// Format: [4 bytes length][JSON payload]
        public static async Task SendMessageAsync(NetworkStream stream, NetworkMessage message, CancellationToken ct = default)
        {
            // Serialize message thành JSON
            string json = JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Chuyển JSON thành bytes UTF-8
            byte[] data = Encoding.UTF8.GetBytes(json);

            // Tạo 4 bytes chứa độ dài message
            byte[] lengthPrefix = BitConverter.GetBytes(data.Length);

            // Gửi length prefix trước
            await stream.WriteAsync(lengthPrefix, 0, 4, ct);

            // Gửi dữ liệu JSON
            await stream.WriteAsync(data, 0, data.Length, ct);

            // Đảm bảo dữ liệu được flush
            await stream.FlushAsync(ct);
        }

        /// Nhận một NetworkMessage từ NetworkStream.
        /// Đọc 4 bytes đầu để biết kích thước, rồi đọc đủ payload.
        public static async Task<NetworkMessage?> ReceiveMessageAsync(NetworkStream stream, CancellationToken ct = default)
        {
            // Đọc 4 bytes đầu tiên (length prefix)
            byte[] lengthBuffer = new byte[4];
            int bytesRead = await ReadExactAsync(stream, lengthBuffer, 4, ct);

            // Nếu không đọc đủ 4 bytes → connection đã đóng
            if (bytesRead < 4) return null;

            // Parse ra độ dài message
            int messageLength = BitConverter.ToInt32(lengthBuffer, 0);

            // Kiểm tra kích thước hợp lệ (max 10MB)
            if (messageLength <= 0 || messageLength > 10 * 1024 * 1024) return null;

            // Đọc đúng số bytes cần thiết
            byte[] dataBuffer = new byte[messageLength];
            bytesRead = await ReadExactAsync(stream, dataBuffer, messageLength, ct);

            if (bytesRead < messageLength) return null;

            // Giải mã UTF-8 → JSON string → NetworkMessage
            string json = Encoding.UTF8.GetString(dataBuffer);
            return JsonSerializer.Deserialize<NetworkMessage>(json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
        }

        /// Đọc chính xác 'count' bytes từ stream.
        /// TCP có thể trả về ít bytes hơn yêu cầu, nên phải đọc vòng lặp.
        private static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int count, CancellationToken ct)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int read = await stream.ReadAsync(buffer, totalRead, count - totalRead, ct);
                if (read == 0) return totalRead; // Connection đã đóng
                totalRead += read;
            }
            return totalRead;
        }

        /// Lấy địa chỉ IP LAN của máy hiện tại.
        /// Quét tất cả interface mạng, ưu tiên IP nội bộ (192.168.x.x, 10.x.x.x)
        public static string GetLocalIPAddress()
        {
            try
            {
                var host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        string ipStr = ip.ToString();
                        // Ưu tiên IP LAN nội bộ
                        if (ipStr.StartsWith("192.168.") || ipStr.StartsWith("10.") || ipStr.StartsWith("172."))
                            return ipStr;
                    }
                }
                // Fallback: trả về IP đầu tiên tìm được
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                        return ip.ToString();
                }
            }
            catch { }
            return "127.0.0.1";
        }

        /// Format số tiền VND cho hiển thị
        public static string FormatVND(decimal amount)
        {
            return string.Format("{0:N0} VNĐ", amount);
        }

        /// Format thời gian còn lại thành MM:SS
        public static string FormatTime(int seconds)
        {
            if (seconds <= 0) return "00:00";
            int min = seconds / 60;
            int sec = seconds % 60;
            return $"{min:D2}:{sec:D2}";
        }
    }
}
