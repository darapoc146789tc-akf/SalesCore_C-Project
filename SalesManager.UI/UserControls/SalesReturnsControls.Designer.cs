namespace SalesManager.UI
{
    partial class SalesReturnsControls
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
            lblSummary = new Label();
            dgvReturns = new DataGridView();
            btnViewDetails = new Button();
            btnViewSale = new Button();
            labelMethodFilter = new Label();
            cmbMethodFilter = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvReturns).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(56, 38);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(359, 54);
            labelTitle.TabIndex = 0;
            labelTitle.UseMnemonic = false;
            labelTitle.Text = "Returns & Refunds";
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
            txtSearch.PlaceholderText = "Return number, invoice or customer";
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
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblSummary.ForeColor = Color.Firebrick;
            lblSummary.Location = new Point(748, 44);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(215, 32);
            lblSummary.TabIndex = 9;
            lblSummary.Text = "0 returns  •  ?0.00";
            // 
            // dgvReturns
            // 
            dgvReturns.AllowUserToAddRows = false;
            dgvReturns.AllowUserToDeleteRows = false;
            dgvReturns.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturns.BackgroundColor = Color.White;
            dgvReturns.BorderStyle = BorderStyle.None;
            dgvReturns.ColumnHeadersHeight = 42;
            dgvReturns.Font = new Font("Segoe UI", 11F);
            dgvReturns.Location = new Point(56, 218);
            dgvReturns.Name = "dgvReturns";
            dgvReturns.ReadOnly = true;
            dgvReturns.RowHeadersVisible = false;
            dgvReturns.RowTemplate.Height = 36;
            dgvReturns.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReturns.Size = new Size(1080, 480);
            dgvReturns.TabIndex = 10;
            dgvReturns.CellDoubleClick += dgvReturns_CellDoubleClick;
            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = SystemColors.Highlight;
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.White;
            btnViewDetails.Location = new Point(56, 714);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(240, 54);
            btnViewDetails.TabIndex = 11;
            btnViewDetails.Text = "View Return Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnViewSale
            // 
            btnViewSale.BackColor = Color.White;
            btnViewSale.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnViewSale.FlatStyle = FlatStyle.Flat;
            btnViewSale.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnViewSale.ForeColor = SystemColors.Highlight;
            btnViewSale.Location = new Point(312, 714);
            btnViewSale.Name = "btnViewSale";
            btnViewSale.Size = new Size(240, 54);
            btnViewSale.TabIndex = 12;
            btnViewSale.Text = "View Original Sale";
            btnViewSale.UseVisualStyleBackColor = false;
            btnViewSale.Click += btnViewSale_Click;
            //
            // labelMethodFilter
            //
            labelMethodFilter.AutoSize = true;
            labelMethodFilter.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            labelMethodFilter.Location = new Point(1045, 112);
            labelMethodFilter.Name = "labelMethodFilter";
            labelMethodFilter.Size = new Size(81, 30);
            labelMethodFilter.TabIndex = 13;
            labelMethodFilter.Text = "Method:";
            //
            // cmbMethodFilter
            //
            cmbMethodFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMethodFilter.Font = new Font("Segoe UI", 13F);
            cmbMethodFilter.FormattingEnabled = true;
            cmbMethodFilter.Items.AddRange(new object[] { "All Methods", "Cash", "Card", "GCash", "Bank Transfer" });
            cmbMethodFilter.Location = new Point(1045, 148);
            cmbMethodFilter.Name = "cmbMethodFilter";
            cmbMethodFilter.Size = new Size(200, 38);
            cmbMethodFilter.TabIndex = 14;
            cmbMethodFilter.SelectedIndexChanged += cmbMethodFilter_SelectedIndexChanged;
            // 
            // SalesReturnsControls
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(cmbMethodFilter);
            Controls.Add(labelMethodFilter);
            Controls.Add(btnViewSale);
            Controls.Add(btnViewDetails);
            Controls.Add(dgvReturns);
            Controls.Add(lblSummary);
            Controls.Add(btnRefresh);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(labelSearch);
            Controls.Add(dtpToDate);
            Controls.Add(labelTo);
            Controls.Add(dtpFromDate);
            Controls.Add(labelFrom);
            Controls.Add(labelTitle);
            Name = "SalesReturnsControls";
            Size = new Size(1547, 1016);
            Load += SalesReturnsControls_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReturns).EndInit();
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
        private Label lblSummary;
        private DataGridView dgvReturns;
        private Button btnViewDetails;
        private Button btnViewSale;
        private Label labelMethodFilter;
        private ComboBox cmbMethodFilter;
    }
}
