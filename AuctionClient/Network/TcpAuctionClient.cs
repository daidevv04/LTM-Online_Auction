using System.Net.Sockets;
using System.Text.Json;
using AuctionClient.Helpers;
using AuctionClient.Models;

namespace AuctionClient.Network
{
    /// TCP Client xử lý kết nối và giao tiếp với server
    public class TcpAuctionClient
    {
        private TcpClient? _tcpClient;
        private NetworkStream? _stream;
        private CancellationTokenSource? _cts;
        private bool _isConnected;

        // ===== Events để Form subscribe =====
        public event Action<string>? OnLog;
        public event Action<NetworkMessage>? OnMessageReceived;
        public event Action? OnDisconnected;
        public event Action? OnConnected;

        public bool IsConnected => _isConnected;

        // Kết nối đến server qua IP và Port.
        // Gửi message "connect" với username.
        // Chờ phản hồi từ server.
        public async Task<(bool Success, string Message)> ConnectAsync(string ip, int port, string username)
        {
            try
            {
                // Tạo kết nối TCP
                _tcpClient = new TcpClient();
                _cts = new CancellationTokenSource();

                OnLog?.Invoke($" Đang kết nối đến {ip}:{port}...");

                // Kết nối với timeout 5 giây
                var connectTask = _tcpClient.ConnectAsync(ip, port);
                if (await Task.WhenAny(connectTask, Task.Delay(5000)) != connectTask)
                {
                    _tcpClient.Close();
                    return (false, "Hết thời gian kết nối (timeout 5s)!");
                }

                await connectTask; // Ném exception nếu có lỗi
                _stream = _tcpClient.GetStream();

                // Gửi message connect
                var connectMsg = new NetworkMessage
                {
                    Type = "connect",
                    Sender = username,
                    Data = JsonSerializer.Serialize(new { Username = username })
                };
                await NetworkHelper.SendMessageAsync(_stream, connectMsg, _cts.Token);

                // Chờ phản hồi từ server
                var response = await NetworkHelper.ReceiveMessageAsync(_stream, _cts.Token);
                if (response == null)
                {
                    _tcpClient.Close();
                    return (false, "Không nhận được phản hồi từ server!");
                }

                if (response.Type == "connect_response")
                {
                    var result = JsonSerializer.Deserialize<JsonElement>(response.Data);
                    bool success = result.GetProperty("Success").GetBoolean();
                    string message = result.GetProperty("Message").GetString() ?? "";

                    if (!success)
                    {
                        _tcpClient.Close();
                        return (false, message);
                    }

                    // Kết nối thành công
                    _isConnected = true;
                    OnLog?.Invoke($" {message}");
                    OnConnected?.Invoke();

                    // Bắt đầu nhận dữ liệu liên tục trên background
                    _ = Task.Run(() => ReceiveLoopAsync(_cts.Token));

                    return (true, message);
                }

                _tcpClient.Close();
                return (false, "Phản hồi không hợp lệ!");
            }
            catch (Exception ex)
            {
                try { _tcpClient?.Close(); } catch { }
                return (false, $"Lỗi kết nối: {ex.Message}");
            }
        }

        // Ngắt kết nối khỏi server
        public void Disconnect()
        {
            if (!_isConnected) return;
            _isConnected = false;

            _cts?.Cancel();

            try { _stream?.Close(); } catch { }
            try { _tcpClient?.Close(); } catch { }

            OnLog?.Invoke("Đã ngắt kết nối");
            OnDisconnected?.Invoke();
        }

        // Gửi message đến server (async, không block UI)
        public async Task SendMessageAsync(NetworkMessage message)
        {
            if (!_isConnected || _stream == null) return;

            try
            {
                await NetworkHelper.SendMessageAsync(_stream, message);
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($" Lỗi gửi: {ex.Message}");
                Disconnect();
            }
        }

        // Vòng lặp nhận message liên tục từ server.
        private async Task ReceiveLoopAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested && _isConnected && _stream != null)
                {
                    var message = await NetworkHelper.ReceiveMessageAsync(_stream, ct);

                    if (message == null)
                    {
                        // Server đã đóng kết nối
                        OnLog?.Invoke(" Mất kết nối với server");
                        break;
                    }

                    // Chuyển message lên Form xử lý
                    OnMessageReceived?.Invoke(message);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (_isConnected)
                    OnLog?.Invoke($" Lỗi nhận dữ liệu: {ex.Message}");
            }
            finally
            {
                if (_isConnected)
                {
                    _isConnected = false;
                    OnDisconnected?.Invoke();
                }
            }
        }
    }
}
