using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using AuctionServer.Helpers;
using AuctionServer.Models;

namespace AuctionServer.Network
{
    /// Thông tin kết nối của một client
    public class ClientConnection
    {
        public User User { get; set; } = new();
        public TcpClient TcpClient { get; set; } = null!;
        public NetworkStream Stream { get; set; } = null!;
        // Lock gửi message – tránh 2 thread ghi đồng thời vào cùng stream
        public SemaphoreSlim SendLock { get; } = new(1, 1);
    }

    /// TCP Server xử lý nhiều client kết nối đồng thời.
    /// Lắng nghe trên một port, accept client, xử lý async.
    public class TcpAuctionServer
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private bool _isRunning;

        // Thread-safe dictionary: username → ClientConnection
        private readonly ConcurrentDictionary<string, ClientConnection> _clients = new();

        // ===== Events để Form subscribe =====
        public event Action<string>? OnLog;
        public event Action<User>? OnClientConnected;
        public event Action<string>? OnClientDisconnected;
        public event Action<string, NetworkMessage>? OnMessageReceived;

        public bool IsRunning => _isRunning;

        /// Lấy danh sách tất cả client đang kết nối
        public List<ClientConnection> GetConnectedClients()
        {
            return _clients.Values.ToList();
        }

        /// Khởi động server trên port chỉ định.
        /// Bắt đầu lắng nghe kết nối mới từ client.
        public Task StartAsync(int port)
        {
            if (_isRunning) return Task.CompletedTask;

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            _isRunning = true;

            string localIp = NetworkHelper.GetLocalIPAddress();
            OnLog?.Invoke($"✅ Server đã khởi động trên {localIp}:{port}");
            OnLog?.Invoke($"📡 Đang chờ client kết nối...");

            // Chạy vòng lặp accept client trên background task
            _ = AcceptClientsAsync(_cts.Token);

            return Task.CompletedTask;
        }

        /// Dừng server, đóng tất cả kết nối
        public void Stop()
        {
            if (!_isRunning) return;
            _isRunning = false;

            // Hủy tất cả task đang chạy
            _cts?.Cancel();

            // Đóng tất cả kết nối client
            foreach (var kvp in _clients)
            {
                try { kvp.Value.TcpClient.Close(); } catch { }
            }
            _clients.Clear();

            // Dừng listener
            try { _listener?.Stop(); } catch { }

            OnLog?.Invoke("🛑 Server đã dừng.");
        }

        /// Vòng lặp chấp nhận client mới (chạy async trên background)
        private async Task AcceptClientsAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    // Chờ client kết nối (async, không block)
                    TcpClient tcpClient = await _listener!.AcceptTcpClientAsync(ct);

                    // Xử lý client mới trên task riêng
                    _ = Task.Run(() => HandleClientAsync(tcpClient, ct), ct);
                }
                catch (OperationCanceledException) { break; }
                catch (ObjectDisposedException) { break; }
                catch (Exception ex)
                {
                    if (_isRunning)
                        OnLog?.Invoke($"⚠️ Lỗi accept: {ex.Message}");
                }
            }
        }

        /// Xử lý một client cụ thể (chạy trên task riêng).
        /// 1) Nhận message đầu tiên (connect)
        /// 2) Đăng ký client
        /// 3) Vòng lặp nhận message liên tục
        private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken ct)
        {
            string? username = null;
            try
            {
                var stream = tcpClient.GetStream();
                var endpoint = (IPEndPoint?)tcpClient.Client.RemoteEndPoint;

                // === Bước 1: Nhận message kết nối ===
                var connectMsg = await NetworkHelper.ReceiveMessageAsync(stream, ct);
                if (connectMsg == null || connectMsg.Type != "connect")
                {
                    tcpClient.Close();
                    return;
                }

                username = connectMsg.Sender;
                if (string.IsNullOrWhiteSpace(username))
                {
                    tcpClient.Close();
                    return;
                }

                // === Bước 2: Kiểm tra username trùng ===
                if (_clients.ContainsKey(username))
                {
                    var errMsg = new NetworkMessage
                    {
                        Type = "connect_response",
                        Data = JsonSerializer.Serialize(new { Success = false, Message = "Tên đã được sử dụng!" })
                    };
                    await NetworkHelper.SendMessageAsync(stream, errMsg, ct);
                    tcpClient.Close();
                    return;
                }

                // === Bước 3: Đăng ký client ===
                var user = new User
                {
                    Username = username,
                    IpAddress = endpoint?.Address.ToString() ?? "unknown",
                    ConnectedAt = DateTime.Now,
                    IsOnline = true
                };

                var connection = new ClientConnection
                {
                    User = user,
                    TcpClient = tcpClient,
                    Stream = stream
                };

                _clients.TryAdd(username, connection);

                // Gửi phản hồi thành công
                var successMsg = new NetworkMessage
                {
                    Type = "connect_response",
                    Data = JsonSerializer.Serialize(new { Success = true, Message = "Kết nối thành công!" })
                };
                await NetworkHelper.SendMessageAsync(stream, successMsg, ct);

                // Thông báo cho Form
                OnLog?.Invoke($" [{username}] đã kết nối từ {user.IpAddress}");
                OnClientConnected?.Invoke(user);

                // === Bước 4: Vòng lặp nhận message ===
                while (!ct.IsCancellationRequested && tcpClient.Connected)
                {
                    var message = await NetworkHelper.ReceiveMessageAsync(stream, ct);
                    if (message == null) break; // Client đã ngắt kết nối

                    message.Sender = username;

                    // Chuyển message lên Service xử lý
                    OnMessageReceived?.Invoke(username, message);
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (_isRunning)
                    OnLog?.Invoke($"⚠️ Lỗi client [{username ?? "unknown"}]: {ex.Message}");
            }
            finally
            {
                // === Dọn dẹp khi client ngắt kết nối ===
                if (username != null)
                {
                    _clients.TryRemove(username, out _);
                    OnLog?.Invoke($" [{username}] đã ngắt kết nối");
                    OnClientDisconnected?.Invoke(username);
                }
                try { tcpClient.Close(); } catch { }
            }
        }

        /// Gửi message đến một client cụ thể theo username
        public async Task SendToClientAsync(string username, NetworkMessage message)
        {
            if (_clients.TryGetValue(username, out var connection))
            {
                await connection.SendLock.WaitAsync();
                try
                {
                    await NetworkHelper.SendMessageAsync(connection.Stream, message);
                }
                catch (Exception)
                {
                    // Client đã mất kết nối
                    _clients.TryRemove(username, out _);
                    OnClientDisconnected?.Invoke(username);
                }
                finally
                {
                    connection.SendLock.Release();
                }
            }
        }

        /// Broadcast message đến TẤT CẢ client đang kết nối
        public async Task BroadcastAsync(NetworkMessage message)
        {
            var disconnected = new List<string>();

            foreach (var kvp in _clients)
            {
                await kvp.Value.SendLock.WaitAsync();
                try
                {
                    // Timeout 3 giây – tránh 1 client lag làm tất cả chờ
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
                    await NetworkHelper.SendMessageAsync(kvp.Value.Stream, message, cts.Token);
                }
                catch
                {
                    disconnected.Add(kvp.Key);
                }
                finally
                {
                    kvp.Value.SendLock.Release();
                }
            }

            // Dọn dẹp client đã mất kết nối
            foreach (var username in disconnected)
            {
                _clients.TryRemove(username, out _);
                OnLog?.Invoke($" [{username}] mất kết nối");
                OnClientDisconnected?.Invoke(username);
            }
        }
    }
}
