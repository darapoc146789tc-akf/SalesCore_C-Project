using System.Drawing.Printing;

namespace SalesManager.UI
{
    partial class SalesInvoiceForm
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
            lblInvoiceNumber = new Label();
            labelDate = new Label();
            lblInvoiceDate = new Label();
            labelCashier = new Label();
            lblCashier = new Label();
            labelCustomer = new Label();
            lblCustomer = new Label();
            labelPayment = new Label();
            lblPaymentMethod = new Label();
            dgvItems = new DataGridView();
            lblSubtotalCaption = new Label();
            lblSubtotal = new Label();
            lblDiscountCaption = new Label();
            lblDiscount = new Label();
            lblTaxCaption = new Label();
            lblTax = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            lblPaidCaption = new Label();
            lblPaid = new Label();
            lblChangeCaption = new Label();
            lblChange = new Label();
            lblRefundedCaption = new Label();
            lblRefunded = new Label();
            btnPrint = new Button();
            btnClose = new Button();
            printDocument = new PrintDocument();
            printPreviewDialog = new PrintPreviewDialog();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Highlight;
            lblTitle.Location = new Point(34, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(246, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sales Invoice";
            // 
            // labelInvoice
            // 
            labelInvoice.AutoSize = true;
            labelInvoice.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelInvoice.Location = new Point(34, 96);
            labelInvoice.Name = "labelInvoice";
            labelInvoice.Size = new Size(119, 28);
            labelInvoice.TabIndex = 1;
            labelInvoice.Text = "Invoice No.:";
            // 
            // lblInvoiceNumber
            // 
            lblInvoiceNumber.AutoSize = true;
            lblInvoiceNumber.Font = new Font("Segoe UI", 12F);
            lblInvoiceNumber.Location = new Point(160, 96);
            lblInvoiceNumber.Name = "lblInvoiceNumber";
            lblInvoiceNumber.Size = new Size(85, 28);
            lblInvoiceNumber.TabIndex = 2;
            lblInvoiceNumber.Text = "INV-0";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelDate.Location = new Point(430, 96);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(60, 28);
            labelDate.TabIndex = 3;
            labelDate.Text = "Date:";
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Font = new Font("Segoe UI", 12F);
            lblInvoiceDate.Location = new Point(500, 96);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(119, 28);
            lblInvoiceDate.TabIndex = 4;
            lblInvoiceDate.Text = "date";
            // 
            // labelCashier
            // 
            labelCashier.AutoSize = true;
            labelCashier.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCashier.Location = new Point(34, 136);
            labelCashier.Name = "labelCashier";
            labelCashier.Size = new Size(91, 28);
            labelCashier.TabIndex = 5;
            labelCashier.Text = "Cashier:";
            // 
            // lblCashier
            // 
            lblCashier.AutoSize = true;
            lblCashier.Font = new Font("Segoe UI", 12F);
            lblCashier.Location = new Point(160, 136);
            lblCashier.Name = "lblCashier";
            lblCashier.Size = new Size(76, 28);
            lblCashier.TabIndex = 6;
            lblCashier.Text = "cashier";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelCustomer.Location = new Point(430, 136);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(101, 28);
            labelCustomer.TabIndex = 7;
            labelCustomer.Text = "Customer:";
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 12F);
            lblCustomer.Location = new Point(540, 136);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(96, 28);
            lblCustomer.TabIndex = 8;
            lblCustomer.Text = "customer";
            // 
            // labelPayment
            // 
            labelPayment.AutoSize = true;
            labelPayment.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            labelPayment.Location = new Point(34, 176);
            labelPayment.Name = "labelPayment";
            labelPayment.Size = new Size(102, 28);
            labelPayment.TabIndex = 9;
            labelPayment.Text = "Payment:";
            // 
            // lblPaymentMethod
            // 
            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 12F);
            lblPaymentMethod.Location = new Point(160, 176);
            lblPaymentMethod.Name = "lblPaymentMethod";
            lblPaymentMethod.Size = new Size(62, 28);
            lblPaymentMethod.TabIndex = 10;
            lblPaymentMethod.Text = "Cash";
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
            dgvItems.Location = new Point(34, 224);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 34;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(980, 250);
            dgvItems.TabIndex = 11;
            // 
            // lblSubtotalCaption
            // 
            lblSubtotalCaption.AutoSize = true;
            lblSubtotalCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblSubtotalCaption.Location = new Point(624, 492);
            lblSubtotalCaption.Name = "lblSubtotalCaption";
            lblSubtotalCaption.Size = new Size(95, 28);
            lblSubtotalCaption.TabIndex = 12;
            lblSubtotalCaption.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI", 12F);
            lblSubtotal.Location = new Point(790, 492);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(224, 28);
            lblSubtotal.TabIndex = 13;
            lblSubtotal.Text = "?0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountCaption
            // 
            lblDiscountCaption.AutoSize = true;
            lblDiscountCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblDiscountCaption.Location = new Point(624, 520);
            lblDiscountCaption.Name = "lblDiscountCaption";
            lblDiscountCaption.Size = new Size(99, 28);
            lblDiscountCaption.TabIndex = 14;
            lblDiscountCaption.Text = "Discount:";
            // 
            // lblDiscount
            // 
            lblDiscount.Font = new Font("Segoe UI", 12F);
            lblDiscount.Location = new Point(790, 520);
            lblDiscount.Name = "lblDiscount";
            lblDiscount.Size = new Size(224, 28);
            lblDiscount.TabIndex = 15;
            lblDiscount.Text = "?0.00";
            lblDiscount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxCaption
            // 
            lblTaxCaption.AutoSize = true;
            lblTaxCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTaxCaption.Location = new Point(624, 548);
            lblTaxCaption.Name = "lblTaxCaption";
            lblTaxCaption.Size = new Size(53, 28);
            lblTaxCaption.TabIndex = 16;
            lblTaxCaption.Text = "VAT:";
            // 
            // lblTax
            // 
            lblTax.Font = new Font("Segoe UI", 12F);
            lblTax.Location = new Point(790, 548);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(224, 28);
            lblTax.TabIndex = 17;
            lblTax.Text = "?0.00";
            lblTax.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotalCaption.ForeColor = SystemColors.Highlight;
            lblTotalCaption.Location = new Point(624, 578);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(75, 35);
            lblTotalCaption.TabIndex = 18;
            lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            lblTotal.ForeColor = SystemColors.Highlight;
            lblTotal.Location = new Point(790, 578);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(224, 35);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "?0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPaidCaption
            // 
            lblPaidCaption.AutoSize = true;
            lblPaidCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblPaidCaption.Location = new Point(624, 620);
            lblPaidCaption.Name = "lblPaidCaption";
            lblPaidCaption.Size = new Size(119, 28);
            lblPaidCaption.TabIndex = 20;
            lblPaidCaption.Text = "Amount Paid:";
            // 
            // lblPaid
            // 
            lblPaid.Font = new Font("Segoe UI", 12F);
            lblPaid.Location = new Point(790, 620);
            lblPaid.Name = "lblPaid";
            lblPaid.Size = new Size(224, 28);
            lblPaid.TabIndex = 21;
            lblPaid.Text = "?0.00";
            lblPaid.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblChangeCaption
            // 
            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(624, 648);
            lblChangeCaption.Name = "lblChangeCaption";
            lblChangeCaption.Size = new Size(85, 28);
            lblChangeCaption.TabIndex = 22;
            lblChangeCaption.Text = "Change:";
            // 
            // lblChange
            // 
            lblChange.Font = new Font("Segoe UI", 12F);
            lblChange.Location = new Point(790, 648);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(224, 28);
            lblChange.TabIndex = 23;
            lblChange.Text = "?0.00";
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblRefundedCaption
            // 
            lblRefundedCaption.AutoSize = true;
            lblRefundedCaption.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblRefundedCaption.ForeColor = Color.Firebrick;
            lblRefundedCaption.Location = new Point(624, 676);
            lblRefundedCaption.Name = "lblRefundedCaption";
            lblRefundedCaption.Size = new Size(106, 28);
            lblRefundedCaption.TabIndex = 24;
            lblRefundedCaption.Text = "Refunded:";
            // 
            // lblRefunded
            // 
            lblRefunded.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblRefunded.ForeColor = Color.Firebrick;
            lblRefunded.Location = new Point(790, 676);
            lblRefunded.Name = "lblRefunded";
            lblRefunded.Size = new Size(224, 28);
            lblRefunded.TabIndex = 25;
            lblRefunded.Text = "?0.00";
            lblRefunded.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnPrint
            // 
            btnPrint.BackColor = SystemColors.Highlight;
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.FlatStyle = FlatStyle.Flat;
            btnPrint.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnPrint.ForeColor = Color.White;
            btnPrint.Location = new Point(34, 716);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(210, 52);
            btnPrint.TabIndex = 26;
            btnPrint.Text = "Print Invoice";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClose.ForeColor = SystemColors.Highlight;
            btnClose.Location = new Point(260, 716);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(150, 52);
            btnClose.TabIndex = 27;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // printDocument
            // 
            printDocument.DocumentName = "Sales Invoice";
            printDocument.PrintPage += printDocument_PrintPage;
            // 
            // printPreviewDialog
            // 
            printPreviewDialog.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog.ClientSize = new Size(760, 620);
            printPreviewDialog.Document = printDocument;
            printPreviewDialog.Enabled = true;
            printPreviewDialog.Icon = null;
            printPreviewDialog.Name = "printPreviewDialog";
            printPreviewDialog.UseAntiAlias = true;
            printPreviewDialog.Visible = false;
            // 
            // SalesInvoiceForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1050, 790);
            Controls.Add(btnClose);
            Controls.Add(btnPrint);
            Controls.Add(lblRefunded);
            Controls.Add(lblRefundedCaption);
            Controls.Add(lblChange);
            Controls.Add(lblChangeCaption);
            Controls.Add(lblPaid);
            Controls.Add(lblPaidCaption);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(lblTax);
            Controls.Add(lblTaxCaption);
            Controls.Add(lblDiscount);
            Controls.Add(lblDiscountCaption);
            Controls.Add(lblSubtotal);
            Controls.Add(lblSubtotalCaption);
            Controls.Add(dgvItems);
            Controls.Add(lblPaymentMethod);
            Controls.Add(labelPayment);
            Controls.Add(lblCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(lblCashier);
            Controls.Add(labelCashier);
            Controls.Add(lblInvoiceDate);
            Controls.Add(labelDate);
            Controls.Add(lblInvoiceNumber);
            Controls.Add(labelInvoice);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesInvoiceForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sales Invoice";
            Load += SalesInvoiceForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelInvoice;
        private Label lblInvoiceNumber;
        private Label labelDate;
        private Label lblInvoiceDate;
        private Label labelCashier;
        private Label lblCashier;
        private Label labelCustomer;
        private Label lblCustomer;
        private Label labelPayment;
        private Label lblPaymentMethod;
        private DataGridView dgvItems;
        private Label lblSubtotalCaption;
        private Label lblSubtotal;
        private Label lblDiscountCaption;
        private Label lblDiscount;
        private Label lblTaxCaption;
        private Label lblTax;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Label lblPaidCaption;
        private Label lblPaid;
        private Label lblChangeCaption;
        private Label lblChange;
        private Label lblRefundedCaption;
        private Label lblRefunded;
        private Button btnPrint;
        private Button btnClose;
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
    }
}
