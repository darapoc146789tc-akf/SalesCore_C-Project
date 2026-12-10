namespace SalesManager.UI
{
    partial class SalesReturnDetailsForm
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
            labelReturnNumber = new Label();
            lblReturnNumber = new Label();
            labelReturnDate = new Label();
            lblReturnDate = new Label();
            labelInvoice = new Label();
            lblInvoiceNumber = new Label();
            labelCustomer = new Label();
            lblCustomer = new Label();
            labelProcessedBy = new Label();
            lblProcessedBy = new Label();
            labelRefund = new Label();
            lblRefundAmount = new Label();
            labelMethod = new Label();
            lblRefundMethod = new Label();
            labelReason = new Label();
            lblReason = new Label();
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
            lblTitle.Size = new Size(323, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Return / Refund Details";
            // 
            // labelReturnNumber
            // 
            labelReturnNumber.AutoSize = true;
            labelReturnNumber.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelReturnNumber.Location = new Point(34, 92);
            labelReturnNumber.Name = "labelReturnNumber";
            labelReturnNumber.Size = new Size(100, 28);
            labelReturnNumber.TabIndex = 1;
            labelReturnNumber.Text = "Return No.";
            // 
            // lblReturnNumber
            // 
            lblReturnNumber.AutoSize = true;
            lblReturnNumber.Font = new Font("Segoe UI", 12F);
            lblReturnNumber.Location = new Point(160, 92);
            lblReturnNumber.Name = "lblReturnNumber";
            lblReturnNumber.Size = new Size(84, 28);
            lblReturnNumber.TabIndex = 2;
            lblReturnNumber.Text = "RET-0";
            // 
            // labelReturnDate
            // 
            labelReturnDate.AutoSize = true;
            labelReturnDate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelReturnDate.Location = new Point(440, 92);
            labelReturnDate.Name = "labelReturnDate";
            labelReturnDate.Size = new Size(60, 28);
            labelReturnDate.TabIndex = 3;
            labelReturnDate.Text = "Date";
            // 
            // lblReturnDate
            // 
            lblReturnDate.AutoSize = true;
            lblReturnDate.Font = new Font("Segoe UI", 12F);
            lblReturnDate.Location = new Point(520, 92);
            lblReturnDate.Name = "lblReturnDate";
            lblReturnDate.Size = new Size(91, 28);
            lblReturnDate.TabIndex = 4;
            lblReturnDate.Text = "date";
            // 
            // labelInvoice
            // 
            labelInvoice.AutoSize = true;
            labelInvoice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelInvoice.Location = new Point(34, 136);
            labelInvoice.Name = "labelInvoice";
            labelInvoice.Size = new Size(99, 28);
            labelInvoice.TabIndex = 5;
            labelInvoice.Text = "Invoice";
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Font = new Font("Segoe UI", 12F);
            lblInvoiceNumber.Location = new Point(160, 136);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(85, 28);
            lblInvoiceNumber.TabIndex = 6;
            lblInvoiceNumber.Text = "INV-0";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCustomer.Location = new Point(440, 136);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(101, 28);
            labelCustomer.TabIndex = 7;
            labelCustomer.Text = "Customer";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 12F);
            lblCustomer.Location = new Point(560, 136);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(96, 28);
            lblCustomer.TabIndex = 8;
            lblCustomer.Text = "customer";
            // 
            // labelProcessedBy
            // 
            labelProcessedBy.AutoSize = true;
            labelProcessedBy.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelProcessedBy.Location = new Point(34, 180);
            labelProcessedBy.Name = "labelProcessedBy";
            labelProcessedBy.Size = new Size(100, 28);
            labelProcessedBy.TabIndex = 9;
            labelProcessedBy.Text = "Processed";
            // 
            // lblProcessedBy
            // 
            lblProcessedBy.AutoSize = true;
            lblProcessedBy.Font = new Font("Segoe UI", 12F);
            lblProcessedBy.Location = new Point(160, 180);
            lblProcessedBy.Name = "lblProcessedBy";
            lblProcessedBy.Size = new Size(64, 28);
            lblProcessedBy.TabIndex = 10;
            lblProcessedBy.Text = "name";
            // 
            // labelRefund
            // 
            labelRefund.AutoSize = true;
            labelRefund.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelRefund.Location = new Point(440, 180);
            labelRefund.Name = "labelRefund";
            labelRefund.Size = new Size(83, 28);
            labelRefund.TabIndex = 11;
            labelRefund.Text = "Refund";
            // 
            // lblRefundAmount
            // 
            lblRefundAmount.AutoSize = true;
            lblRefundAmount.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblRefundAmount.ForeColor = Color.Firebrick;
            lblRefundAmount.Location = new Point(530, 180);
            lblRefundAmount.Name = "lblRefundAmount";
            lblRefundAmount.Size = new Size(60, 28);
            lblRefundAmount.TabIndex = 12;
            lblRefundAmount.Text = "?0.00";
            // 
            // labelMethod
            // 
            labelMethod.AutoSize = true;
            labelMethod.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelMethod.Location = new Point(34, 224);
            labelMethod.Name = "labelMethod";
            labelMethod.Size = new Size(100, 28);
            labelMethod.TabIndex = 13;
            labelMethod.Text = "Method";
            // 
            // lblRefundMethod
            // 
            lblRefundMethod.AutoSize = true;
            lblRefundMethod.Font = new Font("Segoe UI", 12F);
            lblRefundMethod.Location = new Point(160, 224);
            lblRefundMethod.Name = "lblRefundMethod";
            lblRefundMethod.Size = new Size(62, 28);
            lblRefundMethod.TabIndex = 14;
            lblRefundMethod.Text = "Cash";
            // 
            // labelReason
            // 
            labelReason.AutoSize = true;
            labelReason.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelReason.Location = new Point(440, 224);
            labelReason.Name = "labelReason";
            labelReason.Size = new Size(83, 28);
            labelReason.TabIndex = 15;
            labelReason.Text = "Reason";
            // 
            // lblReason
            // 
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI", 12F);
            lblReason.Location = new Point(530, 224);
            lblReason.MaximumSize = new Size(400, 0);
            lblReason.Name = "lblReason";
            lblReason.Size = new Size(69, 28);
            lblReason.TabIndex = 16;
            lblReason.Text = "reason";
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
            dgvItems.Location = new Point(34, 284);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 34;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(940, 300);
            dgvItems.TabIndex = 17;
            // 
            // btnClose
            // 
            btnClose.BackColor = SystemColors.Highlight;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(838, 610);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(136, 50);
            btnClose.TabIndex = 18;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // SalesReturnDetailsForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1010, 680);
            Controls.Add(btnClose);
            Controls.Add(dgvItems);
            Controls.Add(lblReason);
            Controls.Add(labelReason);
            Controls.Add(lblRefundMethod);
            Controls.Add(labelMethod);
            Controls.Add(lblRefundAmount);
            Controls.Add(labelRefund);
            Controls.Add(lblProcessedBy);
            Controls.Add(labelProcessedBy);
            Controls.Add(lblCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(lblInvoiceNumber);
            Controls.Add(labelInvoice);
            Controls.Add(lblReturnDate);
            Controls.Add(labelReturnDate);
            Controls.Add(lblReturnNumber);
            Controls.Add(labelReturnNumber);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesReturnDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Return / Refund Details";
            Load += SalesReturnDetailsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelReturnNumber;
        private Label lblReturnNumber;
        private Label labelReturnDate;
        private Label lblReturnDate;
        private Label labelInvoice;
        private Label lblInvoiceNumber;
        private Label labelCustomer;
        private Label lblCustomer;
        private Label labelProcessedBy;
        private Label lblProcessedBy;
        private Label labelRefund;
        private Label lblRefundAmount;
        private Label labelMethod;
        private Label lblRefundMethod;
        private Label labelReason;
        private Label lblReason;
        private DataGridView dgvItems;
        private Button btnClose;
    }
}
