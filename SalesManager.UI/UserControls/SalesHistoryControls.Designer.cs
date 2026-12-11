namespace SalesManager.UI
{
    partial class SalesHistoryControls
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
            labelFrom = new Label();
            dtpFromDate = new DateTimePicker();
            labelTo = new Label();
            dtpToDate = new DateTimePicker();
            labelSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnRefresh = new Button();
            lblStatus = new Label();
            lblRefunds = new Label();
            dgvSales = new DataGridView();
            btnViewInvoice = new Button();
            btnReturn = new Button();
            btnCrystalReport = new Button();
            labelStatusFilter = new Label();
            cmbStatusFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(56, 38);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(279, 54);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Sales History";
            // 
            // labelFrom
            // 
            labelFrom.AutoSize = true;
            labelFrom.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelFrom.Location = new Point(56, 112);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new Size(70, 30);
            labelFrom.TabIndex = 1;
            labelFrom.Text = "From:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Font = new Font("Segoe UI", 13F);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(56, 148);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(190, 36);
            dtpFromDate.TabIndex = 2;
            // 
            // labelTo
            // 
            labelTo.AutoSize = true;
            labelTo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelTo.Location = new Point(250, 112);
            labelTo.Name = "labelTo";
            labelTo.Size = new Size(46, 30);
            labelTo.TabIndex = 3;
            labelTo.Text = "To:";
            // 
            // dtpToDate
            // 
            dtpToDate.Font = new Font("Segoe UI", 13F);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(250, 148);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(190, 36);
            dtpToDate.TabIndex = 4;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelSearch.Location = new Point(440, 112);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(87, 30);
            labelSearch.TabIndex = 5;
            labelSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 14F);
            txtSearch.Location = new Point(440, 148);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Invoice number, customer or cashier";
            txtSearch.Size = new Size(310, 39);
            txtSearch.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(766, 144);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(125, 48);
            btnSearch.TabIndex = 7;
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
            btnRefresh.Location = new Point(906, 144);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(125, 48);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 13F);
            lblStatus.Location = new Point(1275, 152);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(79, 30);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "0 sales";
            // 
            // lblRefunds
            // 
            lblRefunds.AutoSize = true;
            lblRefunds.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblRefunds.ForeColor = Color.Firebrick;
            lblRefunds.Location = new Point(990, 44);
            lblRefunds.Name = "lblRefunds";
            lblRefunds.Size = new Size(149, 32);
            lblRefunds.TabIndex = 10;
            lblRefunds.Text = "?0.00 refunded";
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.White;
            dgvSales.BorderStyle = BorderStyle.None;
            dgvSales.ColumnHeadersHeight = 42;
            dgvSales.Font = new Font("Segoe UI", 11F);
            dgvSales.Location = new Point(56, 218);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowTemplate.Height = 36;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(1080, 480);
            dgvSales.TabIndex = 11;
            dgvSales.CellDoubleClick += dgvSales_CellDoubleClick;
            // 
            // btnViewInvoice
            // 
            btnViewInvoice.BackColor = SystemColors.Highlight;
            btnViewInvoice.FlatAppearance.BorderSize = 0;
            btnViewInvoice.FlatStyle = FlatStyle.Flat;
            btnViewInvoice.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnViewInvoice.ForeColor = Color.White;
            btnViewInvoice.Location = new Point(56, 714);
            btnViewInvoice.Name = "btnViewInvoice";
            btnViewInvoice.Size = new Size(240, 54);
            btnViewInvoice.TabIndex = 12;
            btnViewInvoice.Text = "View Invoice";
            btnViewInvoice.UseVisualStyleBackColor = false;
            btnViewInvoice.Click += btnViewInvoice_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.White;
            btnReturn.FlatAppearance.BorderColor = Color.Firebrick;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnReturn.ForeColor = Color.Firebrick;
            btnReturn.Location = new Point(312, 714);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(280, 54);
            btnReturn.TabIndex = 13;
            btnReturn.Text = "Return / Refund";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnCrystalReport
            // 
            btnCrystalReport.BackColor = SystemColors.Highlight;
            btnCrystalReport.FlatAppearance.BorderSize = 0;
            btnCrystalReport.FlatStyle = FlatStyle.Flat;
            btnCrystalReport.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCrystalReport.ForeColor = Color.White;
            btnCrystalReport.Location = new Point(608, 714);
            btnCrystalReport.Name = "btnCrystalReport";
            btnCrystalReport.Size = new Size(260, 54);
            btnCrystalReport.TabIndex = 14;
            btnCrystalReport.Text = "Crystal Report";
            btnCrystalReport.UseVisualStyleBackColor = false;
            btnCrystalReport.Click += btnCrystalReport_Click;
            //
            // labelStatusFilter
            //
            labelStatusFilter.AutoSize = true;
            labelStatusFilter.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelStatusFilter.Location = new Point(1045, 112);
            labelStatusFilter.Name = "labelStatusFilter";
            labelStatusFilter.Size = new Size(77, 30);
            labelStatusFilter.TabIndex = 15;
            labelStatusFilter.Text = "Status:";
            //
            // cmbStatusFilter
            //
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.Font = new Font("Segoe UI", 13F);
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "All Statuses", "Completed", "Partially Refunded", "Refunded" });
            cmbStatusFilter.Location = new Point(1045, 148);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(215, 38);
            cmbStatusFilter.TabIndex = 16;
            cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
            // 
            // SalesHistoryControls
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(cmbStatusFilter);
            Controls.Add(labelStatusFilter);
            Controls.Add(btnCrystalReport);
            Controls.Add(btnReturn);
            Controls.Add(btnViewInvoice);
            Controls.Add(dgvSales);
            Controls.Add(lblRefunds);
            Controls.Add(lblStatus);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(dtpToDate);
            Controls.Add(labelTo);
            Controls.Add(dtpFromDate);
            Controls.Add(labelFrom);
            Controls.Add(labelTitle);
            Name = "SalesHistoryControls";
            Size = new Size(1547, 1016);
            Load += SalesHistoryControls_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelFrom;
        private DateTimePicker dtpFromDate;
        private Label labelTo;
        private DateTimePicker dtpToDate;
        private Label labelSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblStatus;
        private Label lblRefunds;
        private DataGridView dgvSales;
        private Button btnViewInvoice;
        private Button btnReturn;
        private Button btnCrystalReport;
        private Label labelStatusFilter;
        private ComboBox cmbStatusFilter;
    }
}
