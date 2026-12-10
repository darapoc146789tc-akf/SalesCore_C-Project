namespace SalesManager.UI
{
    partial class SalesReturnForm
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
            labelInvoice = new Label();
            lblInvoice = new Label();
            labelSaleDate = new Label();
            lblSaleDate = new Label();
            labelCustomer = new Label();
            lblCustomer = new Label();
            labelOriginalTotal = new Label();
            lblOriginalTotal = new Label();
            labelRefunded = new Label();
            lblRefunded = new Label();
            dgvReturnItems = new DataGridView();
            labelMethod = new Label();
            cmbRefundMethod = new ComboBox();
            labelReason = new Label();
            txtReason = new TextBox();
            lblRefundCaption = new Label();
            lblRefundAmount = new Label();
            btnProcessReturn = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReturnItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Highlight;
            lblTitle.Location = new Point(34, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(341, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Process Sales Return";
            // 
            // labelInvoice
            // 
            labelInvoice.AutoSize = true;
            labelInvoice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelInvoice.Location = new Point(34, 90);
            labelInvoice.Name = "labelInvoice";
            labelInvoice.Size = new Size(99, 28);
            labelInvoice.TabIndex = 1;
            labelInvoice.Text = "Invoice:";
            // 
            // lblInvoice
            // 
            lblInvoice.AutoSize = true;
            lblInvoice.Font = new Font("Segoe UI", 12F);
            lblInvoice.Location = new Point(150, 90);
            lblInvoice.Name = "lblInvoice";
            lblInvoice.Size = new Size(85, 28);
            lblInvoice.TabIndex = 2;
            lblInvoice.Text = "INV-0";
            // 
            // labelSaleDate
            // 
            labelSaleDate.AutoSize = true;
            labelSaleDate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelSaleDate.Location = new Point(430, 90);
            labelSaleDate.Name = "labelSaleDate";
            labelSaleDate.Size = new Size(60, 28);
            labelSaleDate.TabIndex = 3;
            labelSaleDate.Text = "Date:";
            // 
            // lblSaleDate
            // 
            lblSaleDate.AutoSize = true;
            lblSaleDate.Font = new Font("Segoe UI", 12F);
            lblSaleDate.Location = new Point(500, 90);
            lblSaleDate.Name = "lblSaleDate";
            lblSaleDate.Size = new Size(100, 28);
            lblSaleDate.TabIndex = 4;
            lblSaleDate.Text = "date";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCustomer.Location = new Point(34, 128);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(101, 28);
            labelCustomer.TabIndex = 5;
            labelCustomer.Text = "Customer:";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 12F);
            lblCustomer.Location = new Point(150, 128);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(96, 28);
            lblCustomer.TabIndex = 6;
            lblCustomer.Text = "customer";
            // 
            // labelOriginalTotal
            // 
            labelOriginalTotal.AutoSize = true;
            labelOriginalTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelOriginalTotal.Location = new Point(430, 128);
            labelOriginalTotal.Name = "labelOriginalTotal";
            labelOriginalTotal.Size = new Size(155, 28);
            labelOriginalTotal.TabIndex = 7;
            labelOriginalTotal.Text = "Original Total:";
            // 
            // lblOriginalTotal
            // 
            lblOriginalTotal.AutoSize = true;
            lblOriginalTotal.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblOriginalTotal.ForeColor = SystemColors.Highlight;
            lblOriginalTotal.Location = new Point(600, 128);
            lblOriginalTotal.Name = "lblOriginalTotal";
            lblOriginalTotal.Size = new Size(60, 28);
            lblOriginalTotal.TabIndex = 8;
            lblOriginalTotal.Text = "?0.00";
            // 
            // labelRefunded
            // 
            labelRefunded.AutoSize = true;
            labelRefunded.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelRefunded.Location = new Point(34, 166);
            labelRefunded.Name = "labelRefunded";
            labelRefunded.Size = new Size(112, 28);
            labelRefunded.TabIndex = 9;
            labelRefunded.Text = "Refunded:";
            // 
            // lblRefunded
            // 
            lblRefunded.AutoSize = true;
            lblRefunded.Font = new Font("Segoe UI", 12F);
            lblRefunded.ForeColor = Color.Firebrick;
            lblRefunded.Location = new Point(150, 166);
            lblRefunded.Name = "lblRefunded";
            lblRefunded.Size = new Size(60, 28);
            lblRefunded.TabIndex = 10;
            lblRefunded.Text = "?0.00";
            // 
            // dgvReturnItems
            // 
            dgvReturnItems.AllowUserToAddRows = false;
            dgvReturnItems.AllowUserToDeleteRows = false;
            dgvReturnItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReturnItems.BackgroundColor = Color.White;
            dgvReturnItems.BorderStyle = BorderStyle.None;
            dgvReturnItems.ColumnHeadersHeight = 38;
            dgvReturnItems.Font = new Font("Segoe UI", 11F);
            dgvReturnItems.Location = new Point(34, 214);
            dgvReturnItems.Name = "dgvReturnItems";
            dgvReturnItems.RowHeadersVisible = false;
            dgvReturnItems.RowTemplate.Height = 34;
            dgvReturnItems.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvReturnItems.Size = new Size(1040, 320);
            dgvReturnItems.TabIndex = 11;
            dgvReturnItems.CellEndEdit += dgvReturnItems_CellEndEdit;
            // 
            // labelMethod
            // 
            labelMethod.AutoSize = true;
            labelMethod.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelMethod.Location = new Point(34, 558);
            labelMethod.Name = "labelMethod";
            labelMethod.Size = new Size(166, 28);
            labelMethod.TabIndex = 12;
            labelMethod.Text = "Refund Method:";
            // 
            // cmbRefundMethod
            // 
            cmbRefundMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRefundMethod.Font = new Font("Segoe UI", 12F);
            cmbRefundMethod.FormattingEnabled = true;
            cmbRefundMethod.Items.AddRange(new object[] { "Cash", "Card", "GCash", "Bank Transfer" });
            cmbRefundMethod.Location = new Point(220, 554);
            cmbRefundMethod.Name = "cmbRefundMethod";
            cmbRefundMethod.Size = new Size(240, 36);
            cmbRefundMethod.TabIndex = 13;
            // 
            // labelReason
            // 
            labelReason.AutoSize = true;
            labelReason.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelReason.Location = new Point(500, 558);
            labelReason.Name = "labelReason";
            labelReason.Size = new Size(81, 28);
            labelReason.TabIndex = 14;
            labelReason.Text = "Reason:";
            // 
            // txtReason
            // 
            txtReason.Font = new Font("Segoe UI", 12F);
            txtReason.Location = new Point(590, 554);
            txtReason.Name = "txtReason";
            txtReason.PlaceholderText = "e.g. Wrong size, damaged item";
            txtReason.Size = new Size(484, 34);
            txtReason.TabIndex = 15;
            // 
            // lblRefundCaption
            // 
            lblRefundCaption.AutoSize = true;
            lblRefundCaption.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblRefundCaption.Location = new Point(34, 620);
            lblRefundCaption.Name = "lblRefundCaption";
            lblRefundCaption.Size = new Size(200, 41);
            lblRefundCaption.TabIndex = 16;
            lblRefundCaption.Text = "Refund Total:";
            // 
            // lblRefundAmount
            // 
            lblRefundAmount.AutoSize = true;
            lblRefundAmount.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblRefundAmount.ForeColor = Color.Firebrick;
            lblRefundAmount.Location = new Point(250, 610);
            lblRefundAmount.Name = "lblRefundAmount";
            lblRefundAmount.Size = new Size(145, 54);
            lblRefundAmount.TabIndex = 17;
            lblRefundAmount.Text = "?0.00";
            // 
            // btnProcessReturn
            // 
            btnProcessReturn.BackColor = Color.Firebrick;
            btnProcessReturn.FlatAppearance.BorderSize = 0;
            btnProcessReturn.FlatStyle = FlatStyle.Flat;
            btnProcessReturn.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnProcessReturn.ForeColor = Color.White;
            btnProcessReturn.Location = new Point(34, 700);
            btnProcessReturn.Name = "btnProcessReturn";
            btnProcessReturn.Size = new Size(250, 54);
            btnProcessReturn.TabIndex = 18;
            btnProcessReturn.Text = "Process Return";
            btnProcessReturn.UseVisualStyleBackColor = false;
            btnProcessReturn.Click += btnProcessReturn_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClose.ForeColor = SystemColors.Highlight;
            btnClose.Location = new Point(300, 700);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 54);
            btnClose.TabIndex = 19;
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // SalesReturnForm
            // 
            AcceptButton = btnProcessReturn;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1110, 785);
            Controls.Add(btnClose);
            Controls.Add(btnProcessReturn);
            Controls.Add(lblRefundAmount);
            Controls.Add(lblRefundCaption);
            Controls.Add(txtReason);
            Controls.Add(labelReason);
            Controls.Add(cmbRefundMethod);
            Controls.Add(labelMethod);
            Controls.Add(dgvReturnItems);
            Controls.Add(lblRefunded);
            Controls.Add(labelRefunded);
            Controls.Add(lblOriginalTotal);
            Controls.Add(labelOriginalTotal);
            Controls.Add(lblCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(lblSaleDate);
            Controls.Add(labelSaleDate);
            Controls.Add(lblInvoice);
            Controls.Add(labelInvoice);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesReturnForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Process Sales Return";
            Load += SalesReturnForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReturnItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelInvoice;
        private Label lblInvoice;
        private Label labelSaleDate;
        private Label lblSaleDate;
        private Label labelCustomer;
        private Label lblCustomer;
        private Label labelOriginalTotal;
        private Label lblOriginalTotal;
        private Label labelRefunded;
        private Label lblRefunded;
        private DataGridView dgvReturnItems;
        private Label labelMethod;
        private ComboBox cmbRefundMethod;
        private Label labelReason;
        private TextBox txtReason;
        private Label lblRefundCaption;
        private Label lblRefundAmount;
        private Button btnProcessReturn;
        private Button btnClose;
    }
}
