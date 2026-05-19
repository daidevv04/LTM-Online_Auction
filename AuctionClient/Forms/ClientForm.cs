using System.Text.Json;
using AuctionClient.Helpers;
using AuctionClient.Models;
using AuctionClient.Services;

namespace AuctionClient.Forms
{
    public partial class ClientForm : Form
    {
        private AuctionClientService _service = null!;
        private int _activeProductId = -1;

        public ClientForm()
        {
            InitializeComponent();
            txtIp.Text = NetworkHelper.GetLocalIPAddress();
            txtUsername.Text = $"User{new Random().Next(100, 999)}";
            InitializeBackend();
        }

        // KHỞI TẠO BACKEND
        private void InitializeBackend()
        {
            _service = new AuctionClientService();

            _service.OnLog += msg => AddLog(msg);
            _service.OnProductsUpdated += products => SafeInvoke(() => UpdateAll(products));
            _service.OnAuctionWinner += msg => SafeInvoke(() =>
            {
                MessageBox.Show(msg, "Kết quả đấu giá", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            _service.OnConnected += () => SafeInvoke(() =>
            {
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                txtIp.Enabled = false;
                txtPort.Enabled = false;
                txtUsername.Enabled = false;
                lblStatus.Text = "Đã kết nối";
                lblStatus.ForeColor = Color.Green;
            });
            _service.OnDisconnected += () => SafeInvoke(() =>
            {
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                txtIp.Enabled = true;
                txtPort.Enabled = true;
                txtUsername.Enabled = true;
                btnBid.Enabled = false;
                lblStatus.Text = "Đã ngắt kết nối";
                lblStatus.ForeColor = Color.Red;
                ResetActiveProduct();
            });
        }

        // KẾT NỐI / NGẮT

        private async void BtnConnect_Click(object? sender, EventArgs e)
        {
            string ip = txtIp.Text.Trim();
            string username = txtUsername.Text.Trim();
            if (string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Nhập đầy đủ IP và Tên!", "Thông báo");
                return;
            }
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Port không hợp lệ!", "Thông báo");
                return;
            }

            btnConnect.Enabled = false;
            btnConnect.Text = "Đang kết nối...";
            var (success, message) = await _service.ConnectAsync(ip, port, username);
            if (!success)
            {
                MessageBox.Show(message, "Lỗi kết nối");
                btnConnect.Enabled = true;
            }
            btnConnect.Text = "Kết nối";
        }

        private void BtnDisconnect_Click(object? sender, EventArgs e)
        {
            _service.Disconnect();
        }

        // ĐẶT GIÁ

        private async void BtnBid_Click(object? sender, EventArgs e)
        {
            if (_activeProductId < 0)
            {
                MessageBox.Show("Chưa có sản phẩm đang đấu giá!", "Thông báo");
                return;
            }
            if (!decimal.TryParse(txtBidPrice.Text.Replace(",", "").Replace(".", ""), out decimal price) || price <= 0)
            {
                MessageBox.Show("Giá không hợp lệ!", "Thông báo");
                return;
            }

            btnBid.Enabled = false;
            await _service.PlaceBidAsync(_activeProductId, price);
            txtBidPrice.Clear();
            btnBid.Enabled = _service.Client.IsConnected && _activeProductId > 0;
        }

        private void TxtBidPrice_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnBid_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        // CHAT
        private async void BtnSendChat_Click(object? sender, EventArgs e)
        {
            string text = txtChat.Text.Trim();
            if (string.IsNullOrEmpty(text) || !_service.Client.IsConnected) return;
            await _service.SendChatAsync(text);
            txtChat.Clear();
        }

        private void TxtChat_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnSendChat_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }

        // CẬP NHẬT GIAO DIỆN
        private void UpdateAll(List<Product> products)
        {
            var active = products.FirstOrDefault(p => p.IsActive);

            if (active != null)
            {
                _activeProductId = active.Id;
                lblProductName.Text = active.Name;
                lblProductDesc.Text = active.Description;
                lblTimer.Text = NetworkHelper.FormatTime(active.RemainingSeconds);
                lblCurrentPrice.Text = $"Giá hiện tại: {active.CurrentPrice:N0} VNĐ";
                lblHighestBidder.Text = $"Người giữ giá: {active.HighestBidder}";
                lblBidCount.Text = $"Bids: {active.BidCount}";

                // Đổi màu timer
                if (active.RemainingSeconds <= 10)
                    lblTimer.ForeColor = Color.Red;
                else if (active.RemainingSeconds <= 30)
                    lblTimer.ForeColor = Color.Orange;
                else
                    lblTimer.ForeColor = Color.Blue;

                // Highlight nếu mình giữ giá
                if (active.HighestBidder == _service.Username)
                {
                    lblHighestBidder.Text = $"Người giữ giá: {active.HighestBidder} (BẠN!)";
                    lblHighestBidder.ForeColor = Color.Green;
                }
                else
                {
                    lblHighestBidder.ForeColor = Color.Black;
                }

                grpActiveProduct.Text = "Sản phẩm đang đấu giá";
                btnBid.Enabled = _service.Client.IsConnected;
            }
            else
            {
                ResetActiveProduct();
            }

            // Grid: Pending + Ended
            dgvProducts.Rows.Clear();
            foreach (var p in products.Where(p => !p.IsActive).OrderBy(p => p.Status).ThenBy(p => p.Order))
            {
                string statusText = p.Status switch { 0 => "Sắp đấu giá", 2 => "Đã kết thúc", _ => "?" };
                string timeText = p.IsPending ? $"{p.TotalDurationSeconds / 60} phút" : "---";
                string bidder = p.IsEnded ? p.HighestBidder : "---";

                int idx = dgvProducts.Rows.Add(p.Id, p.Order, p.Name,
                    $"{p.StartingPrice:N0}", $"{p.CurrentPrice:N0}", bidder, timeText, statusText);

                if (p.IsEnded)
                    dgvProducts.Rows[idx].DefaultCellStyle.BackColor = Color.LightPink;
            }
        }

        private void ResetActiveProduct()
        {
            _activeProductId = -1;
            lblProductName.Text = "Chưa có sản phẩm";
            lblProductDesc.Text = "";
            lblTimer.Text = "--:--";
            lblTimer.ForeColor = Color.Blue;
            lblCurrentPrice.Text = "Giá hiện tại: ---";
            lblHighestBidder.Text = "Người giữ giá: ---";
            lblHighestBidder.ForeColor = Color.Black;
            lblBidCount.Text = "Bids: 0";
            grpActiveProduct.Text = "Sản phẩm đang đấu giá (chờ...)";
            btnBid.Enabled = false;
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
            _service.Disconnect();
            base.OnFormClosing(e);
        }
    }
}
