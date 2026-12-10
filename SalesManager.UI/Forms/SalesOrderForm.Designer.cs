namespace SalesManager.UI
{
    partial class SalesOrderForm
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
            labelCustomer = new Label();
            cmbCustomer = new ComboBox();
            labelProduct = new Label();
            cmbProduct = new ComboBox();
            labelQuantity = new Label();
            numQuantity = new NumericUpDown();
            labelDiscount = new Label();
            numDiscount = new NumericUpDown();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            dgvOrderItems = new DataGridView();
            labelNotes = new Label();
            txtNotes = new TextBox();
            lblSubtotalCaption = new Label();
            lblSubtotal = new Label();
            lblTaxCaption = new Label();
            lblTax = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            btnSaveOrder = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Highlight;
            lblTitle.Location = new Point(40, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(255, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "New Sales Order";
            // 
            // labelCustomer
            // 
            labelCustomer.AutoSize = true;
            labelCustomer.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelCustomer.Location = new Point(40, 105);
            labelCustomer.Name = "labelCustomer";
            labelCustomer.Size = new Size(122, 32);
            labelCustomer.TabIndex = 1;
            labelCustomer.Text = "Customer:";
            // 
            // cmbCustomer
            // 
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Font = new Font("Segoe UI", 14F);
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(180, 100);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(420, 40);
            cmbCustomer.TabIndex = 2;
            // 
            // labelProduct
            // 
            labelProduct.AutoSize = true;
            labelProduct.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelProduct.Location = new Point(40, 167);
            labelProduct.Name = "labelProduct";
            labelProduct.Size = new Size(104, 32);
            labelProduct.TabIndex = 3;
            labelProduct.Text = "Product:";
            // 
            // cmbProduct
            // 
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Font = new Font("Segoe UI", 13F);
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(180, 162);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(760, 38);
            cmbProduct.TabIndex = 4;
            // 
            // labelQuantity
            // 
            labelQuantity.AutoSize = true;
            labelQuantity.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelQuantity.Location = new Point(40, 226);
            labelQuantity.Name = "labelQuantity";
            labelQuantity.Size = new Size(114, 32);
            labelQuantity.TabIndex = 5;
            labelQuantity.Text = "Quantity:";
            // 
            // numQuantity
            // 
            numQuantity.Font = new Font("Segoe UI", 14F);
            numQuantity.Location = new Point(180, 221);
            numQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(140, 39);
            numQuantity.TabIndex = 6;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // labelDiscount
            // 
            labelDiscount.AutoSize = true;
            labelDiscount.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelDiscount.Location = new Point(350, 226);
            labelDiscount.Name = "labelDiscount";
            labelDiscount.Size = new Size(115, 32);
            labelDiscount.TabIndex = 7;
            labelDiscount.Text = "Discount:";
            // 
            // numDiscount
            // 
            numDiscount.DecimalPlaces = 2;
            numDiscount.Font = new Font("Segoe UI", 14F);
            numDiscount.Location = new Point(480, 221);
            numDiscount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numDiscount.Name = "numDiscount";
            numDiscount.Size = new Size(160, 39);
            numDiscount.TabIndex = 8;
            numDiscount.ThousandsSeparator = true;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = SystemColors.Highlight;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(660, 216);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(150, 48);
            btnAddItem.TabIndex = 9;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.FlatAppearance.BorderColor = Color.Firebrick;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.Firebrick;
            btnRemoveItem.Location = new Point(826, 216);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(150, 48);
            btnRemoveItem.TabIndex = 10;
            btnRemoveItem.Text = "Remove";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // dgvOrderItems
            // 
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.BackgroundColor = Color.White;
            dgvOrderItems.BorderStyle = BorderStyle.None;
            dgvOrderItems.ColumnHeadersHeight = 38;
            dgvOrderItems.Font = new Font("Segoe UI", 11F);
            dgvOrderItems.Location = new Point(40, 290);
            dgvOrderItems.Name = "dgvOrderItems";
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.RowTemplate.Height = 34;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.Size = new Size(1110, 300);
            dgvOrderItems.TabIndex = 11;
            // 
            // labelNotes
            // 
            labelNotes.AutoSize = true;
            labelNotes.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelNotes.Location = new Point(40, 608);
            labelNotes.Name = "labelNotes";
            labelNotes.Size = new Size(88, 32);
            labelNotes.TabIndex = 12;
            labelNotes.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Font = new Font("Segoe UI", 13F);
            txtNotes.Location = new Point(150, 604);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(500, 70);
            txtNotes.TabIndex = 13;
            // 
            // lblSubtotalCaption
            // 
            lblSubtotalCaption.AutoSize = true;
            lblSubtotalCaption.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblSubtotalCaption.Location = new Point(700, 608);
            lblSubtotalCaption.Name = "lblSubtotalCaption";
            lblSubtotalCaption.Size = new Size(112, 32);
            lblSubtotalCaption.TabIndex = 14;
            lblSubtotalCaption.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblSubtotal.Location = new Point(890, 608);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(260, 32);
            lblSubtotal.TabIndex = 15;
            lblSubtotal.Text = "?0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTaxCaption
            // 
            lblTaxCaption.AutoSize = true;
            lblTaxCaption.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTaxCaption.Location = new Point(700, 648);
            lblTaxCaption.Name = "lblTaxCaption";
            lblTaxCaption.Size = new Size(55, 32);
            lblTaxCaption.TabIndex = 16;
            lblTaxCaption.Text = "Tax:";
            // 
            // lblTax
            // 
            lblTax.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTax.Location = new Point(890, 648);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(260, 32);
            lblTax.TabIndex = 17;
            lblTax.Text = "?0.00";
            lblTax.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblTotalCaption.ForeColor = SystemColors.Highlight;
            lblTotalCaption.Location = new Point(700, 690);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(96, 41);
            lblTotalCaption.TabIndex = 18;
            lblTotalCaption.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTotal.ForeColor = SystemColors.Highlight;
            lblTotal.Location = new Point(850, 686);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(300, 45);
            lblTotal.TabIndex = 19;
            lblTotal.Text = "?0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnSaveOrder
            // 
            btnSaveOrder.BackColor = SystemColors.Highlight;
            btnSaveOrder.FlatAppearance.BorderSize = 0;
            btnSaveOrder.FlatStyle = FlatStyle.Flat;
            btnSaveOrder.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            btnSaveOrder.ForeColor = Color.White;
            btnSaveOrder.Location = new Point(830, 746);
            btnSaveOrder.Name = "btnSaveOrder";
            btnSaveOrder.Size = new Size(200, 54);
            btnSaveOrder.TabIndex = 20;
            btnSaveOrder.Text = "Save Order";
            btnSaveOrder.UseVisualStyleBackColor = false;
            btnSaveOrder.Click += btnSaveOrder_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.White;
            btnClose.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClose.ForeColor = SystemColors.Highlight;
            btnClose.Location = new Point(1046, 746);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 54);
            btnClose.TabIndex = 21;
            btnClose.Text = "Cancel";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // SalesOrderForm
            // 
            AcceptButton = btnSaveOrder;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(1190, 812);
            Controls.Add(btnClose);
            Controls.Add(btnSaveOrder);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalCaption);
            Controls.Add(lblTax);
            Controls.Add(lblTaxCaption);
            Controls.Add(lblSubtotal);
            Controls.Add(lblSubtotalCaption);
            Controls.Add(txtNotes);
            Controls.Add(labelNotes);
            Controls.Add(dgvOrderItems);
            Controls.Add(btnRemoveItem);
            Controls.Add(btnAddItem);
            Controls.Add(numDiscount);
            Controls.Add(labelDiscount);
            Controls.Add(numQuantity);
            Controls.Add(labelQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(labelProduct);
            Controls.Add(cmbCustomer);
            Controls.Add(labelCustomer);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesOrderForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "New Sales Order";
            Load += SalesOrderForm_Load;
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelCustomer;
        private ComboBox cmbCustomer;
        private Label labelProduct;
        private ComboBox cmbProduct;
        private Label labelQuantity;
        private NumericUpDown numQuantity;
        private Label labelDiscount;
        private NumericUpDown numDiscount;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private DataGridView dgvOrderItems;
        private Label labelNotes;
        private TextBox txtNotes;
        private Label lblSubtotalCaption;
        private Label lblSubtotal;
        private Label lblTaxCaption;
        private Label lblTax;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnSaveOrder;
        private Button btnClose;
    }
}
