namespace SalesManager.UI
{
    partial class SalesOrderDetailsForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            labelOrderNumber = new Label();
            lblOrderNumber = new Label();
            labelDate = new Label();
            lblOrderDate = new Label();
            labelCustomer = new Label();
            lblCustomer = new Label();
            labelCashier = new Label();
            lblCashier = new Label();
            labelStatus = new Label();
            lblStatus = new Label();
            labelTotal = new Label();
            lblTotal = new Label();
            dgvItems = new DataGridView();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Highlight;
            lblTitle.Location = new Point(34, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(276, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sales Order Details";
            // 
            // labelOrderNumber
            // 
            labelOrderNumber.AutoSize = true;
            labelOrderNumber.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelOrderNumber.Location = new Point(34, 92);
            labelOrderNumber.Name = "labelOrderNumber";
            labelOrderNumber.Size = new Size(89, 28);
            labelOrderNumber.TabIndex = 1;
            labelOrderNumber.Text = "Order No.";
            // 
            // lblOrderNumber
            // 
            lblOrderNumber.AutoSize = true;
            lblOrderNumber.Font = new Font("Segoe UI", 12F);
            lblOrderNumber.Location = new Point(150, 92);
            lblOrderNumber.Name = "lblOrderNumber";
            lblOrderNumber.Size = new Size(64, 28);
            lblOrderNumber.TabIndex = 2;
            lblOrderNumber.Text = "SO-0";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelDate.Location = new Point(430, 92);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(60, 28);
            labelDate.TabIndex = 3;
            labelDate.Text = "Date";
            // 
            // lblOrderDate
            // 
            lblOrderDate.AutoSize = true;
            lblOrderDate.Font = new Font("Segoe UI", 12F);
            lblOrderDate.Location = new Point(510, 92);
            lblOrderDate.Name = "lblOrderDate";
            lblOrderDate.Size = new Size(111, 28);
            lblOrderDate.TabIndex = 4;
            lblOrderDate.Text = "date";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCustomer.Location = new Point(34, 136);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(101, 28);
            labelCustomer.TabIndex = 5;
            labelCustomer.Text = "Customer";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 12F);
            lblCustomer.Location = new Point(150, 136);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(91, 28);
            lblCustomer.TabIndex = 6;
            lblCustomer.Text = "customer";
            // 
            // labelCashier
            // 
            labelCashier.AutoSize = true;
            labelCashier.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCashier.Location = new Point(430, 136);
            labelCashier.Name = "labelCashier";
            labelCashier.Size = new Size(79, 28);
            labelCashier.TabIndex = 7;
            labelCashier.Text = "Cashier";
            // 
            // lblCashier
            // 
            lblCashier.AutoSize = true;
            lblCashier.Font = new Font("Segoe UI", 12F);
            lblCashier.Location = new Point(530, 136);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(70, 28);
            lblCashier.TabIndex = 8;
            lblCashier.Text = "cashier";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelStatus.Location = new Point(34, 180);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(73, 28);
            labelStatus.TabIndex = 9;
            labelStatus.Text = "Status";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.Location = new Point(150, 180);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(67, 28);
            lblStatus.TabIndex = 10;
            lblStatus.Text = "status";
            // 
            // labelTotal
            // 
            labelTotal.AutoSize = true;
            labelTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelTotal.Location = new Point(430, 180);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(58, 28);
            labelTotal.TabIndex = 11;
            labelTotal.Text = "Total";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTotal.ForeColor = SystemColors.Highlight;
            lblTotal.Location = new Point(510, 180);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(60, 28);
            lblTotal.TabIndex = 12;
            lblTotal.Text = "?0.00";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.ColumnHeadersHeight = 38;
            dgvItems.Font = new Font("Segoe UI", 11F);
            dgvItems.Location = new Point(34, 232);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 34;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(980, 320);
            dgvItems.TabIndex = 13;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.Highlight;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(878, 574);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(136, 50);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // SalesOrderDetailsForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1050, 645);
            Controls.Add(btnClose);
            Controls.Add(dgvItems);
            Controls.Add(lblTotal);
            Controls.Add(labelTotal);
            Controls.Add(lblStatus);
            Controls.Add(labelStatus);
            Controls.Add(lblCashier);
            Controls.Add(labelCashier);
            Controls.Add(lblCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(lblOrderDate);
            Controls.Add(labelDate);
            Controls.Add(lblOrderNumber);
            Controls.Add(labelOrderNumber);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesOrderDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Order Details";
            Load += SalesOrderDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelOrderNumber;
        private Label lblOrderNumber;
        private Label labelDate;
        private Label lblOrderDate;
        private Label labelCustomer;
        private Label lblCustomer;
        private Label labelCashier;
        private Label lblCashier;
        private Label labelStatus;
        private Label lblStatus;
        private Label labelTotal;
        private Label lblTotal;
        private DataGridView dgvItems;
        private Button btnClose;
    }
}
