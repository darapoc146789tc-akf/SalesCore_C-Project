namespace SalesManager.UI
{
    partial class SalesOrdersControls
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelSearch = new Label();
            txtSearch = new TextBox();
            labelStatus = new Label();
            cmbStatus = new ComboBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            lblStatus = new Label();
            lblPending = new Label();
            dgvOrders = new DataGridView();
            btnNewOrder = new Button();
            btnCompleteOrder = new Button();
            btnCancelOrder = new Button();
            btnViewItems = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(56, 38);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(276, 54);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Sales Orders";
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelSearch.ForeColor = SystemColors.Highlight;
            labelSearch.Location = new Point(56, 112);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(176, 32);
            labelSearch.TabIndex = 1;
            labelSearch.Text = "Search Orders:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 16F);
            txtSearch.Location = new Point(56, 150);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Order number, customer or cashier";
            txtSearch.Size = new Size(470, 43);
            txtSearch.TabIndex = 2;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelStatus.ForeColor = SystemColors.Highlight;
            labelStatus.Location = new Point(552, 112);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(88, 32);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "Status:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Segoe UI", 15F);
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "All", "Pending", "Completed", "Cancelled" });
            cmbStatus.Location = new Point(552, 150);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(200, 43);
            cmbStatus.TabIndex = 4;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(772, 148);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 48);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnRefresh.ForeColor = SystemColors.Highlight;
            btnRefresh.Location = new Point(912, 148);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(130, 48);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 13F);
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Location = new Point(1010, 126);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(89, 30);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "0 orders";
            // 
            // lblPending
            // 
            lblPending.AutoSize = true;
            lblPending.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblPending.ForeColor = SystemColors.Highlight;
            lblPending.Location = new Point(1010, 44);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(164, 32);
            lblPending.TabIndex = 8;
            lblPending.Text = "0 pending";
            // 
            // dgvOrders
            // 
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.ColumnHeadersHeight = 42;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvOrders.Font = new Font("Segoe UI", 11F);
            dgvOrders.Location = new Point(56, 218);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.RowTemplate.Height = 36;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(1080, 480);
            dgvOrders.TabIndex = 9;
            dgvOrders.CellDoubleClick += dgvOrders_CellDoubleClick;
            // 
            // btnNewOrder
            // 
            btnNewOrder.BackColor = SystemColors.Highlight;
            btnNewOrder.FlatAppearance.BorderSize = 0;
            btnNewOrder.FlatStyle = FlatStyle.Flat;
            btnNewOrder.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnNewOrder.ForeColor = Color.White;
            btnNewOrder.Location = new Point(56, 714);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(230, 54);
            btnNewOrder.TabIndex = 10;
            btnNewOrder.Text = "+ New Order";
            btnNewOrder.UseVisualStyleBackColor = false;
            btnNewOrder.Click += btnNewOrder_Click;
            // 
            // btnCompleteOrder
            // 
            btnCompleteOrder.BackColor = SystemColors.Highlight;
            btnCompleteOrder.FlatAppearance.BorderSize = 0;
            btnCompleteOrder.FlatStyle = FlatStyle.Flat;
            btnCompleteOrder.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCompleteOrder.ForeColor = Color.White;
            btnCompleteOrder.Location = new Point(302, 714);
            btnCompleteOrder.Name = "btnCompleteOrder";
            btnCompleteOrder.Size = new Size(230, 54);
            btnCompleteOrder.TabIndex = 11;
            btnCompleteOrder.Text = "Complete Order";
            btnCompleteOrder.UseVisualStyleBackColor = false;
            btnCompleteOrder.Click += btnCompleteOrder_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.BackColor = Color.White;
            btnCancelOrder.FlatAppearance.BorderColor = Color.Firebrick;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.Firebrick;
            btnCancelOrder.Location = new Point(548, 714);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(230, 54);
            btnCancelOrder.TabIndex = 12;
            btnCancelOrder.Text = "Cancel Order";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnViewItems
            // 
            btnViewItems.BackColor = Color.White;
            btnViewItems.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnViewItems.FlatStyle = FlatStyle.Flat;
            btnViewItems.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnViewItems.ForeColor = SystemColors.Highlight;
            btnViewItems.Location = new Point(794, 714);
            btnViewItems.Name = "btnViewItems";
            btnViewItems.Size = new Size(230, 54);
            btnViewItems.TabIndex = 13;
            btnViewItems.Text = "View Items";
            btnViewItems.UseVisualStyleBackColor = false;
            btnViewItems.Click += btnViewItems_Click;
            // 
            // SalesOrdersControls
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(btnViewItems);
            Controls.Add(btnCancelOrder);
            Controls.Add(btnCompleteOrder);
            Controls.Add(btnNewOrder);
            Controls.Add(dgvOrders);
            Controls.Add(lblPending);
            Controls.Add(lblStatus);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(cmbStatus);
            Controls.Add(labelStatus);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(labelTitle);
            Name = "SalesOrdersControls";
            Size = new Size(1547, 1016);
            Load += SalesOrdersControls_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelSearch;
        private TextBox txtSearch;
        private Label labelStatus;
        private ComboBox cmbStatus;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblStatus;
        private Label lblPending;
        private DataGridView dgvOrders;
        private Button btnNewOrder;
        private Button btnCompleteOrder;
        private Button btnCancelOrder;
        private Button btnViewItems;
    }
}
