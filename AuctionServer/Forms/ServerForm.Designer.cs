namespace AuctionServer.Forms
{
    partial class ServerForm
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
            this.grpServer = new GroupBox();
            this.lblStatus = new Label();
            this.btnStop = new Button();
            this.btnStart = new Button();
            this.txtPort = new TextBox();
            this.lblPort = new Label();
            this.lblIp = new Label();

            this.grpProduct = new GroupBox();
            this.lblAuctionInfo = new Label();
            this.btnStartAuction = new Button();
            this.btnDeleteProduct = new Button();
            this.btnEditProduct = new Button();
            this.btnAddProduct = new Button();
            this.txtDuration = new TextBox();
            this.lblDuration = new Label();
            this.txtStartingPrice = new TextBox();
            this.lblPrice = new Label();
            this.txtProductDesc = new TextBox();
            this.lblDesc = new Label();
            this.txtProductName = new TextBox();
            this.lblName = new Label();

            this.pnlMiddle = new Panel();

            this.grpClients = new GroupBox();
            this.lvClients = new ListView();
            this.colUser = new ColumnHeader();
            this.colIp = new ColumnHeader();
            this.colTime = new ColumnHeader();

            this.grpProducts = new GroupBox();
            this.dgvProducts = new DataGridView();
            this.colId = new DataGridViewTextBoxColumn();
            this.colOrder = new DataGridViewTextBoxColumn();
            this.colPName = new DataGridViewTextBoxColumn();
            this.colPDesc = new DataGridViewTextBoxColumn();
            this.colStartPrice = new DataGridViewTextBoxColumn();
            this.colCurrentPrice = new DataGridViewTextBoxColumn();
            this.colBidder = new DataGridViewTextBoxColumn();
            this.colTimeLeft = new DataGridViewTextBoxColumn();
            this.colBids = new DataGridViewTextBoxColumn();
            this.colStatus = new DataGridViewTextBoxColumn();

            this.grpLog = new GroupBox();
            this.lstLog = new ListBox();

            this.grpServer.SuspendLayout();
            this.grpProduct.SuspendLayout();
            this.grpClients.SuspendLayout();
            this.grpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)this.dgvProducts).BeginInit();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // ========== grpServer (Dock=Top, h=55) ==========
            this.grpServer.Controls.Add(this.lblStatus);
            this.grpServer.Controls.Add(this.btnStop);
            this.grpServer.Controls.Add(this.btnStart);
            this.grpServer.Controls.Add(this.txtPort);
            this.grpServer.Controls.Add(this.lblPort);
            this.grpServer.Controls.Add(this.lblIp);
            this.grpServer.Dock = DockStyle.Top;
            this.grpServer.Height = 55;
            this.grpServer.Name = "grpServer";
            this.grpServer.Text = "Server";

            this.lblPort.AutoSize = true;
            this.lblPort.Location = new Point(10, 22);
            this.lblPort.Text = "Port:";

            this.txtPort.Location = new Point(50, 19);
            this.txtPort.Size = new Size(60, 23);
            this.txtPort.Text = "9000";
            this.txtPort.TextAlign = HorizontalAlignment.Center;

            this.btnStart.Location = new Point(120, 18);
            this.btnStart.Size = new Size(90, 28);
            this.btnStart.Text = "Khởi động";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new EventHandler(this.BtnStart_Click);

            this.btnStop.Location = new Point(215, 18);
            this.btnStop.Size = new Size(70, 28);
            this.btnStop.Text = "Dừng";
            this.btnStop.Enabled = false;
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new EventHandler(this.BtnStop_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(300, 22);
            this.lblStatus.ForeColor = Color.Red;
            this.lblStatus.Text = "Chưa khởi động";

            this.lblIp.AutoSize = true;
            this.lblIp.Location = new Point(500, 22);
            this.lblIp.Text = "IP: ...";

            // ========== grpProduct (Dock=Top, h=90) ==========
            this.grpProduct.Controls.Add(this.lblAuctionInfo);
            this.grpProduct.Controls.Add(this.btnStartAuction);
            this.grpProduct.Controls.Add(this.btnDeleteProduct);
            this.grpProduct.Controls.Add(this.btnEditProduct);
            this.grpProduct.Controls.Add(this.btnAddProduct);
            this.grpProduct.Controls.Add(this.txtDuration);
            this.grpProduct.Controls.Add(this.lblDuration);
            this.grpProduct.Controls.Add(this.txtStartingPrice);
            this.grpProduct.Controls.Add(this.lblPrice);
            this.grpProduct.Controls.Add(this.txtProductDesc);
            this.grpProduct.Controls.Add(this.lblDesc);
            this.grpProduct.Controls.Add(this.txtProductName);
            this.grpProduct.Controls.Add(this.lblName);
            this.grpProduct.Dock = DockStyle.Top;
            this.grpProduct.Height = 90;
            this.grpProduct.Name = "grpProduct";
            this.grpProduct.Text = "Quản lý sản phẩm";

            this.lblName.AutoSize = true;
            this.lblName.Location = new Point(10, 25);
            this.lblName.Text = "Tên:";

            this.txtProductName.Location = new Point(40, 22);
            this.txtProductName.Size = new Size(150, 23);

            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new Point(200, 25);
            this.lblDesc.Text = "Mô tả:";

            this.txtProductDesc.Location = new Point(248, 22);
            this.txtProductDesc.Size = new Size(150, 23);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new Point(410, 25);
            this.lblPrice.Text = "Giá:";

            this.txtStartingPrice.Location = new Point(440, 22);
            this.txtStartingPrice.Size = new Size(100, 23);
            this.txtStartingPrice.TextAlign = HorizontalAlignment.Right;

            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new Point(550, 25);
            this.lblDuration.Text = "Phút:";

            this.txtDuration.Location = new Point(585, 22);
            this.txtDuration.Size = new Size(40, 23);
            this.txtDuration.Text = "3";
            this.txtDuration.TextAlign = HorizontalAlignment.Center;

            this.btnAddProduct.Location = new Point(10, 55);
            this.btnAddProduct.Size = new Size(80, 28);
            this.btnAddProduct.Text = "Thêm";
            this.btnAddProduct.UseVisualStyleBackColor = true;
            this.btnAddProduct.Click += new EventHandler(this.BtnAddProduct_Click);

            this.btnEditProduct.Location = new Point(95, 55);
            this.btnEditProduct.Size = new Size(80, 28);
            this.btnEditProduct.Text = "Cập nhật";
            this.btnEditProduct.Visible = false;
            this.btnEditProduct.UseVisualStyleBackColor = true;
            this.btnEditProduct.Click += new EventHandler(this.BtnEditProduct_Click);

            this.btnDeleteProduct.Location = new Point(180, 55);
            this.btnDeleteProduct.Size = new Size(70, 28);
            this.btnDeleteProduct.Text = "Xóa";
            this.btnDeleteProduct.UseVisualStyleBackColor = true;
            this.btnDeleteProduct.Click += new EventHandler(this.BtnDeleteProduct_Click);

            this.btnStartAuction.Location = new Point(280, 55);
            this.btnStartAuction.Size = new Size(200, 28);
            this.btnStartAuction.Text = "Bắt đầu đấu giá SP tiếp theo";
            this.btnStartAuction.UseVisualStyleBackColor = true;
            this.btnStartAuction.Click += new EventHandler(this.BtnStartAuction_Click);

            this.lblAuctionInfo.AutoSize = true;
            this.lblAuctionInfo.Location = new Point(500, 60);
            this.lblAuctionInfo.Text = "";

            // ========== grpLog (Dock=Bottom, h=180) ==========
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.Dock = DockStyle.Bottom;
            this.grpLog.Height = 180;
            this.grpLog.Name = "grpLog";
            this.grpLog.Text = "Log hoạt động";

            this.lstLog.Dock = DockStyle.Fill;
            this.lstLog.IntegralHeight = false;

            // ========== pnlMiddle (Dock=Fill) ==========
            this.pnlMiddle.Dock = DockStyle.Fill;
            this.pnlMiddle.Padding = new Padding(0, 3, 0, 3);

            // --- grpClients (Dock=Left, w=250) ---
            this.grpClients.Controls.Add(this.lvClients);
            this.grpClients.Dock = DockStyle.Left;
            this.grpClients.Width = 250;
            this.grpClients.Name = "grpClients";
            this.grpClients.Text = "Clients Online (0)";

            this.lvClients.Columns.AddRange(new ColumnHeader[] { this.colUser, this.colIp, this.colTime });
            this.lvClients.Dock = DockStyle.Fill;
            this.lvClients.FullRowSelect = true;
            this.lvClients.GridLines = true;
            this.lvClients.View = View.Details;

            this.colUser.Text = "User";
            this.colUser.Width = 80;
            this.colIp.Text = "IP";
            this.colIp.Width = 90;
            this.colTime.Text = "Lúc";
            this.colTime.Width = 55;

            // --- grpProducts (Dock=Fill) ---
            this.grpProducts.Controls.Add(this.dgvProducts);
            this.grpProducts.Dock = DockStyle.Fill;
            this.grpProducts.Name = "grpProducts";
            this.grpProducts.Text = "Danh sách sản phẩm";

            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Columns.AddRange(new DataGridViewColumn[] {
                this.colId, this.colOrder, this.colPName, this.colPDesc,
                this.colStartPrice, this.colCurrentPrice, this.colBidder,
                this.colTimeLeft, this.colBids, this.colStatus
            });
            this.dgvProducts.Dock = DockStyle.Fill;
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.SelectionChanged += new EventHandler(this.DgvProducts_SelectionChanged);

            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.FillWeight = 30;
            this.colOrder.HeaderText = "#";
            this.colOrder.Name = "colOrder";
            this.colOrder.FillWeight = 25;
            this.colPName.HeaderText = "Tên SP";
            this.colPName.Name = "colPName";
            this.colPName.FillWeight = 100;
            this.colPDesc.HeaderText = "Mô tả";
            this.colPDesc.Name = "colPDesc";
            this.colPDesc.FillWeight = 80;
            this.colStartPrice.HeaderText = "Giá khởi điểm";
            this.colStartPrice.Name = "colStartPrice";
            this.colStartPrice.FillWeight = 70;
            this.colCurrentPrice.HeaderText = "Giá hiện tại";
            this.colCurrentPrice.Name = "colCurrentPrice";
            this.colCurrentPrice.FillWeight = 70;
            this.colBidder.HeaderText = "Người giữ giá";
            this.colBidder.Name = "colBidder";
            this.colBidder.FillWeight = 70;
            this.colTimeLeft.HeaderText = "Thời gian";
            this.colTimeLeft.Name = "colTimeLeft";
            this.colTimeLeft.FillWeight = 50;
            this.colBids.HeaderText = "Bids";
            this.colBids.Name = "colBids";
            this.colBids.FillWeight = 30;
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Name = "colStatus";
            this.colStatus.FillWeight = 70;

            // Thứ tự Add trong pnlMiddle: Fill trước, Left sau
            this.pnlMiddle.Controls.Add(this.grpProducts);
            this.pnlMiddle.Controls.Add(this.grpClients);

            // ========== ServerForm ==========
            // Thứ tự Add: Fill → Bottom → Top (ngược lại)
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(984, 661);
            this.Controls.Add(this.pnlMiddle);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpProduct);
            this.Controls.Add(this.grpServer);
            this.MinimumSize = new Size(800, 600);
            this.Name = "ServerForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Auction Server - Hệ thống đấu giá";
            this.grpServer.ResumeLayout(false);
            this.grpServer.PerformLayout();
            this.grpProduct.ResumeLayout(false);
            this.grpProduct.PerformLayout();
            this.grpClients.ResumeLayout(false);
            this.grpProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)this.dgvProducts).EndInit();
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GroupBox grpServer;
        private Label lblStatus;
        private Button btnStop;
        private Button btnStart;
        private TextBox txtPort;
        private Label lblPort;
        private Label lblIp;

        private GroupBox grpProduct;
        private Label lblAuctionInfo;
        private Button btnStartAuction;
        private Button btnDeleteProduct;
        private Button btnEditProduct;
        private Button btnAddProduct;
        private TextBox txtDuration;
        private Label lblDuration;
        private TextBox txtStartingPrice;
        private Label lblPrice;
        private TextBox txtProductDesc;
        private Label lblDesc;
        private TextBox txtProductName;
        private Label lblName;

        private Panel pnlMiddle;

        private GroupBox grpClients;
        private ListView lvClients;
        private ColumnHeader colUser;
        private ColumnHeader colIp;
        private ColumnHeader colTime;

        private GroupBox grpProducts;
        private DataGridView dgvProducts;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colOrder;
        private DataGridViewTextBoxColumn colPName;
        private DataGridViewTextBoxColumn colPDesc;
        private DataGridViewTextBoxColumn colStartPrice;
        private DataGridViewTextBoxColumn colCurrentPrice;
        private DataGridViewTextBoxColumn colBidder;
        private DataGridViewTextBoxColumn colTimeLeft;
        private DataGridViewTextBoxColumn colBids;
        private DataGridViewTextBoxColumn colStatus;

        private GroupBox grpLog;
        private ListBox lstLog;
    }
}
