using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using AuctionClient.Models;

namespace AuctionClient.Helpers
{
    public static class NetworkHelper
    {
        public static async Task SendMessageAsync(NetworkStream stream, NetworkMessage message, CancellationToken ct = default)
        {
            string json = JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            byte[] data = Encoding.UTF8.GetBytes(json);
            byte[] lengthPrefix = BitConverter.GetBytes(data.Length);
            await stream.WriteAsync(lengthPrefix, 0, 4, ct);
            await stream.WriteAsync(data, 0, data.Length, ct);
            await stream.FlushAsync(ct);
        }

        public static async Task<NetworkMessage?> ReceiveMessageAsync(NetworkStream stream, CancellationToken ct = default)
        {
            byte[] lengthBuffer = new byte[4];
            int bytesRead = await ReadExactAsync(stream, lengthBuffer, 4, ct);
            if (bytesRead < 4) return null;

            int messageLength = BitConverter.ToInt32(lengthBuffer, 0);
            if (messageLength <= 0 || messageLength > 10 * 1024 * 1024) return null;

            byte[] dataBuffer = new byte[messageLength];
            bytesRead = await ReadExactAsync(stream, dataBuffer, messageLength, ct);
            if (bytesRead < messageLength) return null;

            string json = Encoding.UTF8.GetString(dataBuffer);
            return JsonSerializer.Deserialize<NetworkMessage>(json, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
        }

        private static async Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int count, CancellationToken ct)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int read = await stream.ReadAsync(buffer, totalRead, count - totalRead, ct);
                if (read == 0) return totalRead;
                totalRead += read;
            }
            return totalRead;
        }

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
                        if (ipStr.StartsWith("192.168.") || ipStr.StartsWith("10.") || ipStr.StartsWith("172."))
                            return ipStr;
                    }
                }
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                        return ip.ToString();
                }
            }
            catch { }
            return "127.0.0.1";
        }

        public static string FormatVND(decimal amount) => string.Format("{0:N0} VNĐ", amount);

        public static string FormatTime(int seconds)
        {
            if (seconds <= 0) return "00:00";
            return $"{seconds / 60:D2}:{seconds % 60:D2}";
        }
    }
}
