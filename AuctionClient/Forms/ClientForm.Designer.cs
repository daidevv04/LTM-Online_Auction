namespace AuctionClient.Forms
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpConnection = new GroupBox();
            this.lblStatus = new Label();
            this.btnDisconnect = new Button();
            this.btnConnect = new Button();
            this.txtUsername = new TextBox();
            this.lblUser = new Label();
            this.txtPort = new TextBox();
            this.lblPort = new Label();
            this.txtIp = new TextBox();
            this.lblIp = new Label();

            this.grpActiveProduct = new GroupBox();
            this.lblBidCount = new Label();
            this.lblHighestBidder = new Label();
            this.lblCurrentPrice = new Label();
            this.lblTimer = new Label();
            this.lblProductDesc = new Label();
            this.lblProductName = new Label();
            this.btnBid = new Button();
            this.txtBidPrice = new TextBox();
            this.lblBidLabel = new Label();

            this.pnlBottom = new Panel();

            this.grpProducts = new GroupBox();
            this.dgvProducts = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colOrder = new DataGridViewTextBoxColumn();
            this.colName = new DataGridViewTextBoxColumn();
            this.colStartPrice = new DataGridViewTextBoxColumn();
            this.colCurrentPrice = new DataGridViewTextBoxColumn();
            this.colBidder = new DataGridViewTextBoxColumn();
            this.colTime = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();

            this.grpLog = new GroupBox();
            this.lstLog = new ListBox();

            this.grpChat = new GroupBox();
            this.btnSendChat = new Button();
            this.txtChat = new TextBox();

            this.grpConnection.SuspendLayout();
            this.grpActiveProduct.SuspendLayout();
            this.grpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvProducts).BeginInit();
            this.grpLog.SuspendLayout();
            this.grpChat.SuspendLayout();
            this.SuspendLayout();

            // ========== grpConnection (Dock=Top, h=55) ==========
            this.grpConnection.Controls.Add(this.lblStatus);
            this.grpConnection.Controls.Add(this.btnDisconnect);
            this.grpConnection.Controls.Add(this.btnConnect);
            this.grpConnection.Controls.Add(this.txtUsername);
            this.grpConnection.Controls.Add(this.lblUser);
            this.grpConnection.Controls.Add(this.txtPort);
            this.grpConnection.Controls.Add(this.lblPort);
            this.grpConnection.Controls.Add(this.txtIp);
            this.grpConnection.Controls.Add(this.lblIp);
            this.grpConnection.Dock = DockStyle.Top;
            this.grpConnection.Height = 55;
            this.grpConnection.Name = "grpConnection";
            this.grpConnection.Text = "Kết nối Server";

            this.lblIp.AutoSize = true;
            this.lblIp.Location = new Point(10, 22);
            this.lblIp.Text = "IP:";

            this.txtIp.Location = new Point(30, 19);
            this.txtIp.Size = new Size(120, 23);
            this.txtIp.TextAlign = HorizontalAlignment.Center;

            this.lblPort.AutoSize = true;
            this.lblPort.Location = new Point(158, 22);
            this.lblPort.Text = "Port:";

            this.txtPort.Location = new Point(190, 19);
            this.txtPort.Size = new Size(55, 23);
            this.txtPort.Text = "9000";
            this.txtPort.TextAlign = HorizontalAlignment.Center;

            this.lblUser.AutoSize = true;
            this.lblUser.Location = new Point(255, 22);
            this.lblUser.Text = "Tên:";

            this.txtUsername.Location = new Point(285, 19);
            this.txtUsername.Size = new Size(100, 23);
            this.txtUsername.TextAlign = HorizontalAlignment.Center;

            this.btnConnect.Location = new Point(395, 18);
            this.btnConnect.Size = new Size(85, 28);
            this.btnConnect.Text = "Kết nối";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new EventHandler(this.BtnConnect_Click);

            this.btnDisconnect.Location = new Point(485, 18);
            this.btnDisconnect.Size = new Size(85, 28);
            this.btnDisconnect.Text = "Ngắt";
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new EventHandler(this.BtnDisconnect_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(580, 22);
            this.lblStatus.ForeColor = Color.Red;
            this.lblStatus.Text = "Chưa kết nối";

            // ========== grpActiveProduct (Dock=Top, h=135) ==========
            this.grpActiveProduct.Controls.Add(this.lblBidCount);
            this.grpActiveProduct.Controls.Add(this.lblHighestBidder);
            this.grpActiveProduct.Controls.Add(this.lblCurrentPrice);
            this.grpActiveProduct.Controls.Add(this.lblTimer);
            this.grpActiveProduct.Controls.Add(this.lblProductDesc);
            this.grpActiveProduct.Controls.Add(this.lblProductName);
            this.grpActiveProduct.Controls.Add(this.btnBid);
            this.grpActiveProduct.Controls.Add(this.txtBidPrice);
            this.grpActiveProduct.Controls.Add(this.lblBidLabel);
            this.grpActiveProduct.Dock = DockStyle.Top;
            this.grpActiveProduct.Height = 135;
            this.grpActiveProduct.Name = "grpActiveProduct";
            this.grpActiveProduct.Text = "Sản phẩm đang đấu giá";

            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new Point(10, 22);
            this.lblProductName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblProductName.Text = "Chưa có sản phẩm";

            this.lblProductDesc.AutoSize = true;
            this.lblProductDesc.Location = new Point(10, 48);
            this.lblProductDesc.Text = "";

            this.lblTimer.AutoSize = true;
            this.lblTimer.Location = new Point(600, 20);
            this.lblTimer.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTimer.ForeColor = Color.Blue;
            this.lblTimer.Text = "--:--";

            this.lblCurrentPrice.AutoSize = true;
            this.lblCurrentPrice.Location = new Point(10, 70);
            this.lblCurrentPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCurrentPrice.ForeColor = Color.Green;
            this.lblCurrentPrice.Text = "Giá hiện tại: ---";

            this.lblHighestBidder.AutoSize = true;
            this.lblHighestBidder.Location = new Point(250, 72);
            this.lblHighestBidder.Text = "Người giữ giá: ---";

            this.lblBidCount.AutoSize = true;
            this.lblBidCount.Location = new Point(450, 72);
            this.lblBidCount.Text = "Bids: 0";

            this.lblBidLabel.AutoSize = true;
            this.lblBidLabel.Location = new Point(10, 102);
            this.lblBidLabel.Text = "Đặt giá (VNĐ):";

            this.txtBidPrice.Location = new Point(110, 99);
            this.txtBidPrice.Size = new Size(150, 23);
            this.txtBidPrice.TextAlign = HorizontalAlignment.Right;
            this.txtBidPrice.KeyDown += new KeyEventHandler(this.TxtBidPrice_KeyDown);

            this.btnBid.Location = new Point(270, 97);
            this.btnBid.Size = new Size(100, 28);
            this.btnBid.Text = "ĐẶT GIÁ";
            this.btnBid.Enabled = false;
            this.btnBid.UseVisualStyleBackColor = true;
            this.btnBid.Click += new EventHandler(this.BtnBid_Click);

            // ========== grpChat (Dock=Bottom, h=50) ==========
            this.grpChat.Controls.Add(this.btnSendChat);
            this.grpChat.Controls.Add(this.txtChat);
            this.grpChat.Dock = DockStyle.Bottom;
            this.grpChat.Height = 50;
            this.grpChat.Name = "grpChat";
            this.grpChat.Text = "Chat";

            this.txtChat.Location = new Point(10, 19);
            this.txtChat.Size = new Size(600, 23);
            this.txtChat.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.txtChat.KeyDown += new KeyEventHandler(this.TxtChat_KeyDown);

            this.btnSendChat.Location = new Point(620, 18);
            this.btnSendChat.Size = new Size(60, 25);
            this.btnSendChat.Text = "Gửi";
            this.btnSendChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnSendChat.UseVisualStyleBackColor = true;
            this.btnSendChat.Click += new EventHandler(this.BtnSendChat_Click);

            // ========== pnlBottom (Dock=Fill) chứa Products + Log ==========
            this.pnlBottom.Dock = DockStyle.Fill;

            // --- grpLog (Dock=Bottom, h=180) trong pnlBottom ---
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Dock = DockStyle.Bottom;
            this.grpLog.Height = 180;
            this.grpLog.Name = "grpLog";
            this.grpLog.Text = "Log hoạt động";

            this.lstLog.Dock = DockStyle.Fill;
            this.lstLog.IntegralHeight = false;
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.ScrollAlwaysVisible = true;

            // --- grpProducts (Dock=Fill) trong pnlBottom ---
            this.grpProducts.Controls.Add(this.dgvProducts);
            this.grpProducts.Dock = DockStyle.Fill;
            this.grpProducts.Name = "grpProducts";
            this.grpProducts.Text = "Danh sách sản phẩm";

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Columns.AddRange(new DataGridViewColumn[] {
                this.colId, this.colOrder, this.colName, this.colStartPrice,
                this.colCurrentPrice, this.colBidder, this.colTime, this.colStatus
            });
            this.dgvProducts.Dock = DockStyle.Fill;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.ScrollBars = ScrollBars.Both;

            this.colId.HeaderText = "ID"; this.colId.Name = "colId"; this.colId.FillWeight = 25;
            this.colOrder.HeaderText = "#"; this.colOrder.Name = "colOrder"; this.colOrder.FillWeight = 20;
            this.colName.HeaderText = "Tên SP"; this.colName.Name = "colName"; this.colName.FillWeight = 120;
            this.colStartPrice.HeaderText = "Giá khởi điểm"; this.colStartPrice.Name = "colStartPrice"; this.colStartPrice.FillWeight = 75;
            this.colCurrentPrice.HeaderText = "Giá hiện tại"; this.colCurrentPrice.Name = "colCurrentPrice"; this.colCurrentPrice.FillWeight = 75;
            this.colBidder.HeaderText = "Người thắng"; this.colBidder.Name = "colBidder"; this.colBidder.FillWeight = 70;
            this.colTime.HeaderText = "Thời gian"; this.colTime.Name = "colTime"; this.colTime.FillWeight = 50;
            this.colStatus.HeaderText = "Trạng thái"; this.colStatus.Name = "colStatus"; this.colStatus.FillWeight = 60;

            // Add vào pnlBottom: Fill trước, Bottom sau
            this.pnlBottom.Controls.Add(this.grpProducts);
            this.pnlBottom.Controls.Add(this.grpLog);

            // ========== ClientForm ==========
            // Thứ tự: Fill → Bottom → Top
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(784, 661);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.grpChat);
            this.Controls.Add(this.grpActiveProduct);
            this.Controls.Add(this.grpConnection);
            this.MinimumSize = new Size(700, 550);
            this.Name = "ClientForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Auction Client - Đấu giá Online";
            this.grpConnection.ResumeLayout(false);
            this.grpConnection.PerformLayout();
            this.grpActiveProduct.ResumeLayout(false);
            this.grpActiveProduct.PerformLayout();
            this.grpProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvProducts).EndInit();
            this.grpLog.ResumeLayout(false);
            this.grpChat.ResumeLayout(false);
            this.grpChat.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private GroupBox grpConnection;
        private Label lblStatus;
        private Button btnDisconnect;
        private Button btnConnect;
        private TextBox txtUsername;
        private Label lblUser;
        private TextBox txtPort;
        private Label lblPort;
        private TextBox txtIp;
        private Label lblIp;

        private GroupBox grpActiveProduct;
        private Label lblBidCount;
        private Label lblHighestBidder;
        private Label lblCurrentPrice;
        private Label lblTimer;
        private Label lblProductDesc;
        private Label lblProductName;
        private Button btnBid;
        private TextBox txtBidPrice;
        private Label lblBidLabel;

        private Panel pnlBottom;

        private GroupBox grpProducts;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colOrder;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colStartPrice;
        private DataGridViewTextBoxColumn colCurrentPrice;
        private DataGridViewTextBoxColumn colBidder;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colStatus;

        private GroupBox grpLog;
        private ListBox lstLog;

        private GroupBox grpChat;
        private Button btnSendChat;
        private TextBox txtChat;
    }
}
