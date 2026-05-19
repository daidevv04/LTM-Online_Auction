using System.Text.Json;
using AuctionServer.Helpers;
using AuctionServer.Models;
using AuctionServer.Network;
using AuctionServer.Services;

namespace AuctionServer.Forms
{
    public partial class ServerForm : Form
    {
        private TcpAuctionServer _server = null!;
        private AuctionService _auctionService = null!;
        private int _selectedProductId = -1;
        private bool _isRefreshing = false;
        private bool _isAuctionLocked = false;

        public ServerForm()
        {
            InitializeComponent();
            lblIp.Text = $"IP LAN: {NetworkHelper.GetLocalIPAddress()}";
            InitializeBackend();
        }

        // KHỞI TẠO BACKEND

        private void InitializeBackend()
        {
            _server = new TcpAuctionServer();
            _auctionService = new AuctionService();

            _server.OnLog += msg => AddLog(msg);
            _server.OnClientConnected += OnClientConnected;
            _server.OnClientDisconnected += OnClientDisconnectedHandler;
            _server.OnMessageReceived += OnMessageReceived;

            _auctionService.OnLog += msg => AddLog(msg);
            _auctionService.OnProductsUpdated += OnProductsUpdated;
            _auctionService.OnAuctionEnded += OnAuctionEnded;
            _auctionService.OnAuctionStarted += p => SafeInvoke(() =>
            {
                UpdateAuctionInfo();
                UpdateInputLockState();
                AddLog("🔒 Đấu giá bắt đầu - Đã khóa phần quản lý sản phẩm");
            });
            _auctionService.OnAllAuctionsCompleted += () => SafeInvoke(() =>
            {
                lblAuctionInfo.Text = "Tất cả đấu giá hoàn tất!";
                btnStartAuction.Enabled = false;
                UpdateInputLockState();
                AddLog("🔓 Tất cả đấu giá hoàn tất - Đã mở khóa quản lý sản phẩm");
            });
        }

        // SERVER START / STOP

        private async void BtnStart_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port) || port < 1024 || port > 65535)
            {
                MessageBox.Show("Port phải từ 1024-65535!", "Lỗi");
                return;
            }
            try
            {
                await _server.StartAsync(port);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                txtPort.Enabled = false;
                lblStatus.Text = "Đang chạy";
                lblStatus.ForeColor = Color.Green;
                UpdateProductGrid(_auctionService.GetProducts());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi");
            }
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            _auctionService.StopTimer();
            _server.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtPort.Enabled = true;
            lblStatus.Text = "Đã dừng";
            lblStatus.ForeColor = Color.Red;
        }

        // QUẢN LÝ SẢN PHẨM

        private int GetDurationMinutes()
        {
            if (int.TryParse(txtDuration.Text, out int mins) && mins >= 1)
                return mins;
            return 3;
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            if (_isAuctionLocked) { AddLog("⚠️ Không thể thêm sản phẩm khi đấu giá đang diễn ra!"); return; }
            string name = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Nhập tên sản phẩm!", "Thông báo");
                return;
            }
            if (!decimal.TryParse(txtStartingPrice.Text.Replace(",", "").Replace(".", ""), out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá không hợp lệ!", "Thông báo");
                return;
            }

            _auctionService.AddProduct(name, txtProductDesc.Text.Trim(), price, GetDurationMinutes());
            ClearInputAndResetMode();
            RefreshProductGrid();
            _ = BroadcastProducts();
        }

        private void BtnEditProduct_Click(object? sender, EventArgs e)
        {
            if (_isAuctionLocked) { AddLog("⚠️ Không thể sửa sản phẩm khi đấu giá đang diễn ra!"); return; }
            if (_selectedProductId < 0) return;
            string name = txtProductName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Nhập tên sản phẩm!", "Thông báo");
                return;
            }
            if (!decimal.TryParse(txtStartingPrice.Text.Replace(",", "").Replace(".", ""), out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá không hợp lệ!", "Thông báo");
                return;
            }

            var (ok, msg) = _auctionService.EditProduct(_selectedProductId, name, txtProductDesc.Text.Trim(), price, GetDurationMinutes());
            if (!ok) MessageBox.Show(msg, "Lỗi");
            ClearInputAndResetMode();
            RefreshProductGrid();
            _ = BroadcastProducts();
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            if (_isAuctionLocked) { AddLog("⚠️ Không thể xóa sản phẩm khi đấu giá đang diễn ra!"); return; }
            if (_selectedProductId < 0) return;
            if (MessageBox.Show("Xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            var (ok, msg) = _auctionService.RemoveProduct(_selectedProductId);
            if (!ok) MessageBox.Show(msg, "Lỗi");
            ClearInputAndResetMode();
            RefreshProductGrid();
            _ = BroadcastProducts();
        }

        private void BtnStartAuction_Click(object? sender, EventArgs e)
        {
            if (lvClients.Items.Count == 0)
            {
                MessageBox.Show("Chưa có client nào kết nối!", "Thông báo");
                return;
            }
            var (ok, msg) = _auctionService.StartNextAuction();
            if (!ok) { MessageBox.Show(msg, "Thông báo"); return; }
            UpdateAuctionInfo();
            RefreshProductGrid();
            _ = BroadcastProducts();
        }
        // CHỌN SẢN PHẨM TRÊN GRID

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isRefreshing) return;
            if (dgvProducts.SelectedRows.Count > 0)
            {
                var row = dgvProducts.SelectedRows[0];
                _selectedProductId = Convert.ToInt32(row.Cells["colId"].Value);
                string status = row.Cells["colStatus"].Value?.ToString() ?? "";

                if (status.Contains("Chờ"))
                {
                    txtProductName.Text = row.Cells["colPName"].Value?.ToString() ?? "";
                    txtProductDesc.Text = row.Cells["colPDesc"].Value?.ToString() ?? "";
                    txtStartingPrice.Text = row.Cells["colStartPrice"].Value?.ToString()?.Replace(",", "") ?? "";
                    string timeStr = row.Cells["colTimeLeft"].Value?.ToString()?.Replace("p", "") ?? "3";
                    if (int.TryParse(timeStr, out int mins)) txtDuration.Text = mins.ToString();

                    btnAddProduct.Visible = false;
                    btnEditProduct.Visible = true;
                }
                else
                {
                    ClearInputAndResetMode();
                }
            }
        }

        private void ClearInputAndResetMode()
        {
            _selectedProductId = -1;
            txtProductName.Clear();
            txtProductDesc.Clear();
            txtStartingPrice.Clear();
            txtDuration.Text = "3";
            btnAddProduct.Visible = true;
            btnEditProduct.Visible = false;
        }

        private void UpdateAuctionInfo()
        {
            var (pending, active, ended, total) = _auctionService.GetCounts();
            lblAuctionInfo.Text = $"Chờ: {pending} | Đang: {active} | Xong: {ended}/{total}";
            btnStartAuction.Enabled = active == 0 && pending > 0;
            UpdateInputLockState();
        }

        /// Khóa/mở khóa phần nhập liệu sản phẩm khi đấu giá đang diễn ra
        private void UpdateInputLockState()
        {
            var (_, active, _, _) = _auctionService.GetCounts();
            _isAuctionLocked = active > 0;

            // Khóa/mở các ô nhập liệu
            txtProductName.Enabled = !_isAuctionLocked;
            txtProductDesc.Enabled = !_isAuctionLocked;
            txtStartingPrice.Enabled = !_isAuctionLocked;
            txtDuration.Enabled = !_isAuctionLocked;

            // Khóa/mở các nút CRUD
            btnAddProduct.Enabled = !_isAuctionLocked;
            btnEditProduct.Enabled = !_isAuctionLocked;
            btnDeleteProduct.Enabled = !_isAuctionLocked;

            // Đổi text GroupBox để người dùng biết trạng thái
            grpProduct.Text = _isAuctionLocked
                ? "Quản lý sản phẩm (🔒 Đang đấu giá - không thể chỉnh sửa)"
                : "Quản lý sản phẩm";
        }

        // NETWORK EVENTS
        private void OnClientConnected(User user)
        {
            SafeInvoke(() =>
            {
                var item = new ListViewItem(user.Username);
                item.SubItems.Add(user.IpAddress);
                item.SubItems.Add(user.ConnectedAt.ToString("HH:mm:ss"));
                lvClients.Items.Add(item);
                grpClients.Text = $"Clients Online ({lvClients.Items.Count})";
            });
            _ = SendProductListToClient(user.Username);
        }

        private async Task SendProductListToClient(string username)
        {
            var msg = new NetworkMessage { Type = "product_list", Sender = "Server", Data = _auctionService.GetProductsJson() };
            await _server.SendToClientAsync(username, msg);
        }

        private void OnClientDisconnectedHandler(string username)
        {
            SafeInvoke(() =>
            {
                for (int i = 0; i < lvClients.Items.Count; i++)
                    if (lvClients.Items[i].Text == username) { lvClients.Items.RemoveAt(i); break; }
                grpClients.Text = $"Clients Online ({lvClients.Items.Count})";
            });
        }

        private void OnMessageReceived(string username, NetworkMessage message)
        {
            switch (message.Type)
            {
                case "bid": HandleBid(username, message.Data); break;
                case "chat": _ = _server.BroadcastAsync(message); break;
            }
        }

        // XỬ LÝ BID
        private async void HandleBid(string username, string data)
        {
            try
            {
                var bidMsg = JsonSerializer.Deserialize<BidMessage>(data, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                if (bidMsg == null) return;

                var (success, resultMessage, product) = _auctionService.ProcessBid(username, bidMsg.ProductId, bidMsg.Price);
                var response = new NetworkMessage { Type = "bid_response", Sender = "Server", Data = JsonSerializer.Serialize(new { Success = success, Message = resultMessage }) };
                await _server.SendToClientAsync(username, response);

                if (success && product != null)
                {
                    await BroadcastProducts();
                    var notify = new NetworkMessage { Type = "server_message", Sender = "Server", Data = JsonSerializer.Serialize(new { Message = $"{username} đặt giá {bidMsg.Price:N0} VNĐ cho [{product.Name}]" }) };
                    await _server.BroadcastAsync(notify);
                }
            }
            catch (Exception ex) { AddLog($"Lỗi bid: {ex.Message}"); }
        }

        // CẬP NHẬT SẢN PHẨM + KẾT THÚC
        private void OnProductsUpdated(List<Product> products)
        {
            SafeInvoke(() => { UpdateProductGrid(products); UpdateAuctionInfo(); });
            _ = BroadcastProducts();
        }

        private async void OnAuctionEnded(Product product, string winner)
        {
            var msg = new NetworkMessage
            {
                Type = "winner", Sender = "Server",
                Data = JsonSerializer.Serialize(new { ProductId = product.Id, ProductName = product.Name, Winner = winner, Price = product.CurrentPrice })
            };
            await _server.BroadcastAsync(msg);
            SafeInvoke(() => UpdateAuctionInfo());
        }

        private async Task BroadcastProducts()
        {
            if (!_server.IsRunning) return;
            var msg = new NetworkMessage { Type = "update", Sender = "Server", Data = _auctionService.GetProductsJson() };
            await _server.BroadcastAsync(msg);
        }

        // CẬP NHẬT GRID
        private void RefreshProductGrid()
        {
            _isRefreshing = true;
            UpdateProductGrid(_auctionService.GetProducts());
            _isRefreshing = false;
        }

        private void UpdateProductGrid(List<Product> products)
        {
            dgvProducts.Rows.Clear();
            foreach (var p in products)
            {
                string statusText = p.Status switch { 0 => "Chờ đấu giá", 1 => "Đang đấu giá", 2 => "Đã kết thúc", _ => "?" };
                string timeText = p.Status == 1 ? NetworkHelper.FormatTime(p.RemainingSeconds) : (p.Status == 0 ? $"{p.TotalDurationSeconds / 60}p" : "00:00");

                int idx = dgvProducts.Rows.Add(p.Id, p.Order, p.Name, p.Description,
                    $"{p.StartingPrice:N0}", $"{p.CurrentPrice:N0}", p.HighestBidder, timeText, p.BidCount, statusText);

                if (p.Status == 1)
                    dgvProducts.Rows[idx].DefaultCellStyle.BackColor = Color.LightGreen;
                else if (p.Status == 2)
                    dgvProducts.Rows[idx].DefaultCellStyle.BackColor = Color.LightPink;
            }
        }

        // HELPERS
        private void AddLog(string message)
        {
            SafeInvoke(() =>
            {
                lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
                lstLog.TopIndex = lstLog.Items.Count - 1;
            });
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired) BeginInvoke(action); else action();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _auctionService.StopTimer();
            _server.Stop();
            base.OnFormClosing(e);
        }
    }
}
