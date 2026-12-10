namespace SalesManager.UI
{
    partial class AdminNavigationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            drawerPanel = new Panel();
            btnDashboard = new Button();
            btnReports = new Button();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblUsername = new Label();
            lblRole = new Label();
            btnLogout = new Button();
            btnProducts = new Button();
            btnInventory = new Button();
            btnCustomers = new Button();
            btnSalesOrders = new Button();
            btnSalesHistory = new Button();
            btnReturns = new Button();
            contentPanel = new Panel();
            titleBar = new DashboardTitleBar();
            drawerPanel.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // drawerPanel
            // 
            drawerPanel.BackColor = SystemColors.Highlight;
            drawerPanel.Controls.Add(btnDashboard);
            drawerPanel.Controls.Add(btnReports);
            drawerPanel.Controls.Add(panel1);
            drawerPanel.Controls.Add(btnLogout);
            drawerPanel.Controls.Add(btnProducts);
            drawerPanel.Controls.Add(btnInventory);
            drawerPanel.Controls.Add(btnCustomers);
            drawerPanel.Controls.Add(btnSalesOrders);
            drawerPanel.Controls.Add(btnSalesHistory);
            drawerPanel.Controls.Add(btnReturns);
            drawerPanel.AutoScroll = false;
            drawerPanel.Dock = DockStyle.Left;
            drawerPanel.Location = new Point(0, 64);
            drawerPanel.Name = "drawerPanel";
            drawerPanel.Size = new Size(373, 1016);
            drawerPanel.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = SystemColors.Highlight;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Image = Properties.Resources.icon_home;
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 330);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(24, 0, 0, 0);
            btnDashboard.Size = new Size(373, 46);
            btnDashboard.TabIndex = 2;
            btnDashboard.Text = "  Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = SystemColors.Highlight;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnReports.ForeColor = Color.White;
            btnReports.Image = Properties.Resources.icon_report;
            btnReports.ImageAlign = ContentAlignment.MiddleLeft;
            btnReports.Location = new Point(0, 666);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(24, 0, 0, 0);
            btnReports.Size = new Size(373, 46);
            btnReports.TabIndex = 7;
            btnReports.Text = "  Reports";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 48, 86);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblUsername);
            panel1.Controls.Add(lblRole);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(373, 324);
            panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icon_admin;
            pictureBox1.Location = new Point(100, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(170, 136);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            lblUsername.ForeColor = SystemColors.Control;
            lblUsername.Location = new Point(26, 194);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(316, 37);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Administrator";
            lblUsername.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 14F);
            lblRole.ForeColor = SystemColors.Control;
            lblRole.Location = new Point(56, 248);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(262, 37);
            lblRole.TabIndex = 8;
            lblRole.Text = "Administrator";
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = SystemColors.Highlight;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Image = Properties.Resources.icon_logout;
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 714);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(24, 0, 0, 0);
            btnLogout.Size = new Size(373, 46);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "  Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnProducts
            // 
            btnProducts.BackColor = SystemColors.Highlight;
            btnProducts.FlatAppearance.BorderSize = 0;
            btnProducts.FlatStyle = FlatStyle.Flat;
            btnProducts.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnProducts.ForeColor = Color.White;
            btnProducts.Image = Properties.Resources.icon_product;
            btnProducts.ImageAlign = ContentAlignment.MiddleLeft;
            btnProducts.Location = new Point(0, 378);
            btnProducts.Name = "btnProducts";
            btnProducts.Padding = new Padding(24, 0, 0, 0);
            btnProducts.Size = new Size(373, 46);
            btnProducts.TabIndex = 3;
            btnProducts.Text = "  Products";
            btnProducts.TextAlign = ContentAlignment.MiddleLeft;
            btnProducts.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnProducts.UseVisualStyleBackColor = false;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnInventory
            // 
            btnInventory.BackColor = SystemColors.Highlight;
            btnInventory.FlatAppearance.BorderSize = 0;
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnInventory.ForeColor = Color.White;
            btnInventory.Image = Properties.Resources.icon_inventory;
            btnInventory.ImageAlign = ContentAlignment.MiddleLeft;
            btnInventory.Location = new Point(0, 426);
            btnInventory.Name = "btnInventory";
            btnInventory.Padding = new Padding(24, 0, 0, 0);
            btnInventory.Size = new Size(373, 46);
            btnInventory.TabIndex = 4;
            btnInventory.Text = "  Inventory";
            btnInventory.TextAlign = ContentAlignment.MiddleLeft;
            btnInventory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnInventory.UseVisualStyleBackColor = false;
            btnInventory.Click += btnInventory_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.BackColor = SystemColors.Highlight;
            btnCustomers.FlatAppearance.BorderSize = 0;
            btnCustomers.FlatStyle = FlatStyle.Flat;
            btnCustomers.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnCustomers.ForeColor = Color.White;
            btnCustomers.Image = Properties.Resources.users;
            btnCustomers.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomers.Location = new Point(0, 474);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Padding = new Padding(24, 0, 0, 0);
            btnCustomers.Size = new Size(373, 46);
            btnCustomers.TabIndex = 9;
            btnCustomers.Text = "  Customers";
            btnCustomers.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomers.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCustomers.UseVisualStyleBackColor = false;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnSalesOrders
            // 
            btnSalesOrders.BackColor = SystemColors.Highlight;
            btnSalesOrders.FlatAppearance.BorderSize = 0;
            btnSalesOrders.FlatStyle = FlatStyle.Flat;
            btnSalesOrders.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnSalesOrders.ForeColor = Color.White;
            btnSalesOrders.Image = Properties.Resources.icon_sale;
            btnSalesOrders.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalesOrders.Location = new Point(0, 522);
            btnSalesOrders.Name = "btnSalesOrders";
            btnSalesOrders.Padding = new Padding(24, 0, 0, 0);
            btnSalesOrders.Size = new Size(373, 46);
            btnSalesOrders.TabIndex = 10;
            btnSalesOrders.Text = "  Sales Orders";
            btnSalesOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnSalesOrders.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSalesOrders.UseVisualStyleBackColor = false;
            btnSalesOrders.Click += btnSalesOrders_Click;
            // 
            // btnSalesHistory
            // 
            btnSalesHistory.BackColor = SystemColors.Highlight;
            btnSalesHistory.FlatAppearance.BorderSize = 0;
            btnSalesHistory.FlatStyle = FlatStyle.Flat;
            btnSalesHistory.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnSalesHistory.ForeColor = Color.White;
            btnSalesHistory.Image = Properties.Resources.icon_report;
            btnSalesHistory.ImageAlign = ContentAlignment.MiddleLeft;
            btnSalesHistory.Location = new Point(0, 570);
            btnSalesHistory.Name = "btnSalesHistory";
            btnSalesHistory.Padding = new Padding(24, 0, 0, 0);
            btnSalesHistory.Size = new Size(373, 46);
            btnSalesHistory.TabIndex = 11;
            btnSalesHistory.Text = "  Sales History";
            btnSalesHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnSalesHistory.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSalesHistory.UseVisualStyleBackColor = false;
            btnSalesHistory.Click += btnSalesHistory_Click;
            // 
            // btnReturns
            // 
            btnReturns.BackColor = SystemColors.Highlight;
            btnReturns.FlatAppearance.BorderSize = 0;
            btnReturns.FlatStyle = FlatStyle.Flat;
            btnReturns.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            btnReturns.ForeColor = Color.White;
            btnReturns.Image = Properties.Resources.icon_discount;
            btnReturns.ImageAlign = ContentAlignment.MiddleLeft;
            btnReturns.Location = new Point(0, 618);
            btnReturns.Name = "btnReturns";
            btnReturns.Padding = new Padding(24, 0, 0, 0);
            btnReturns.Size = new Size(373, 46);
            btnReturns.TabIndex = 12;
            btnReturns.Text = "  Returns";
            btnReturns.TextAlign = ContentAlignment.MiddleLeft;
            btnReturns.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnReturns.UseVisualStyleBackColor = false;
            btnReturns.Click += btnReturns_Click;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(373, 64);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1547, 1016);
            contentPanel.TabIndex = 1;
            contentPanel.Paint += contentPanel_Paint;
            // 
            // titleBar
            // 
            titleBar.BackColor = Color.FromArgb(3, 12, 42);
            titleBar.Dock = DockStyle.Top;
            titleBar.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            titleBar.Location = new Point(0, 0);
            titleBar.Name = "titleBar";
            titleBar.Size = new Size(1920, 64);
            titleBar.TabIndex = 2;
            titleBar.Click += titleBar_Click;
            // 
            // AdminNavigationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1920, 1080);
            Controls.Add(contentPanel);
            Controls.Add(drawerPanel);
            Controls.Add(titleBar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminNavigationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminDashboard";
            WindowState = FormWindowState.Maximized;
            Load += AdminDashboard_Load;
            drawerPanel.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel drawerPanel;
        private Button btnLogout;
        private Button btnDashboard;
        private Button btnProducts;
        private Label lblUsername;
        private Button btnInventory;
        private Button btnCustomers;
        private Button btnSalesOrders;
        private Button btnSalesHistory;
        private Button btnReturns;
        private Button btnReports;
        private Label lblRole;
        private Panel panel1;
        private Panel contentPanel;
        private DashboardTitleBar titleBar;
        private PictureBox pictureBox1;
    }
}