using System.Text.Json;
using AuctionClient.Models;
using AuctionClient.Network;

namespace AuctionClient.Services
{
    /// Service xử lý logic đấu giá phía client
    public class AuctionClientService
    {
        private readonly TcpAuctionClient _client;
        private List<Product> _products = new();
        private string _username = string.Empty;

        // ===== Events =====
        public event Action<string>? OnLog;
        public event Action<List<Product>>? OnProductsUpdated;
        public event Action<string>? OnAuctionWinner;
        public event Action<string>? OnChatReceived;
        public event Action? OnConnected;
        public event Action? OnDisconnected;

        public TcpAuctionClient Client => _client;
        public string Username => _username;
        public List<Product> Products => _products;

        public AuctionClientService()
        {
            _client = new TcpAuctionClient();

            // Subscribe vào events của TcpClient
            _client.OnLog += msg => OnLog?.Invoke(msg);
            _client.OnConnected += () => OnConnected?.Invoke();
            _client.OnDisconnected += () => OnDisconnected?.Invoke();
            _client.OnMessageReceived += HandleMessage;
        }

        // Kết nối đến server
        public async Task<(bool Success, string Message)> ConnectAsync(string ip, int port, string username)
        {
            _username = username;
            return await _client.ConnectAsync(ip, port, username);
        }

        // Ngắt kết nối
        public void Disconnect()
        {
            _client.Disconnect();
        }

        // Gửi lệnh đặt giá đến server
        public async Task PlaceBidAsync(int productId, decimal price)
        {
            var bidMsg = new BidMessage
            {
                Username = _username,
                ProductId = productId,
                Price = price,
                BidTime = DateTime.Now
            };

            var message = new NetworkMessage
            {
                Type = "bid",
                Sender = _username,
                Data = JsonSerializer.Serialize(bidMsg, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                })
            };

            await _client.SendMessageAsync(message);
        }

        // Gửi tin nhắn chat
        public async Task SendChatAsync(string text)
        {
            var message = new NetworkMessage
            {
                Type = "chat",
                Sender = _username,
                Data = JsonSerializer.Serialize(new { Username = _username, Message = text })
            };

            await _client.SendMessageAsync(message);
        }

        // Xử lý message nhận từ server theo Type
        private void HandleMessage(NetworkMessage message)
        {
            try
            {
                switch (message.Type)
                {
                    case "product_list":
                        HandleProductList(message.Data);
                        break;

                    case "update":
                        HandleProductList(message.Data);
                        break;

                    case "bid_response":
                        HandleBidResponse(message.Data);
                        break;

                    case "winner":
                    case "auction_end":
                        HandleWinner(message.Data);
                        break;

                    case "server_message":
                        HandleServerMessage(message.Data);
                        break;

                    case "chat":
                        HandleChat(message.Data);
                        break;

                    default:
                        OnLog?.Invoke($"📩 [{message.Type}]: {message.Data}");
                        break;
                }
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"⚠️ Lỗi xử lý message: {ex.Message}");
            }
        }

        private void HandleProductList(string data)
        {
            var products = JsonSerializer.Deserialize<List<Product>>(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            if (products != null)
            {
                _products = products;
                OnProductsUpdated?.Invoke(_products);
            }
        }

        private void HandleBidResponse(string data)
        {
            var result = JsonSerializer.Deserialize<JsonElement>(data);
            bool success = result.GetProperty("Success").GetBoolean();
            string msg = result.GetProperty("Message").GetString() ?? "";

            if (success)
                OnLog?.Invoke($"✅ {msg}");
            else
                OnLog?.Invoke($"❌ {msg}");
        }

        private void HandleWinner(string data)
        {
            var result = JsonSerializer.Deserialize<JsonElement>(data);
            string productName = result.GetProperty("ProductName").GetString() ?? "";
            string winner = result.GetProperty("Winner").GetString() ?? "";
            decimal price = result.GetProperty("Price").GetDecimal();

            string announcement = $"🏆 [{productName}] - Người thắng: {winner} - Giá: {price:N0} VNĐ";
            OnLog?.Invoke(announcement);
            OnAuctionWinner?.Invoke(announcement);
        }

        private void HandleServerMessage(string data)
        {
            var result = JsonSerializer.Deserialize<JsonElement>(data);
            string msg = result.GetProperty("Message").GetString() ?? data;
            OnLog?.Invoke($"📢 Server: {msg}");
        }

        private void HandleChat(string data)
        {
            var result = JsonSerializer.Deserialize<JsonElement>(data);
            string user = result.GetProperty("Username").GetString() ?? "";
            string msg = result.GetProperty("Message").GetString() ?? "";
            OnChatReceived?.Invoke($"💬 [{user}]: {msg}");
            OnLog?.Invoke($"💬 [{user}]: {msg}");
        }
    }
}
