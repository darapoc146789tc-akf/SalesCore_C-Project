namespace SalesManager.UI
{
    partial class SalesPaymentForm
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
            labelAmountDue = new Label();
            lblAmountDue = new Label();
            labelPayment = new Label();
            numPaymentAmount = new NumericUpDown();
            labelMethod = new Label();
            cmbPaymentMethod = new ComboBox();
            labelChange = new Label();
            lblChange = new Label();
            btnPay = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numPaymentAmount).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.Highlight;
            lblTitle.Location = new Point(36, 26);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Complete Sales Order";
            // 
            // labelAmountDue
            // 
            labelAmountDue.AutoSize = true;
            labelAmountDue.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            labelAmountDue.Location = new Point(36, 103);
            labelAmountDue.Name = "labelAmountDue";
            labelAmountDue.Size = new Size(158, 35);
            labelAmountDue.TabIndex = 1;
            labelAmountDue.Text = "Amount Due:";
            // 
            // lblAmountDue
            // 
            lblAmountDue.AutoSize = true;
            lblAmountDue.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblAmountDue.ForeColor = SystemColors.Highlight;
            lblAmountDue.Location = new Point(318, 91);
            lblAmountDue.Name = "lblAmountDue";
            lblAmountDue.Size = new Size(137, 50);
            lblAmountDue.TabIndex = 2;
            lblAmountDue.Text = "?0.00";
            // 
            // labelPayment
            // 
            labelPayment.AutoSize = true;
            labelPayment.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelPayment.Location = new Point(36, 166);
            labelPayment.Name = "labelPayment";
            labelPayment.Size = new Size(226, 32);
            labelPayment.TabIndex = 3;
            labelPayment.Text = "Payment Amount:";
            // 
            // numPaymentAmount
            // 
            numPaymentAmount.DecimalPlaces = 2;
            numPaymentAmount.Font = new Font("Segoe UI", 16F);
            numPaymentAmount.Location = new Point(36, 205);
            numPaymentAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPaymentAmount.Name = "numPaymentAmount";
            numPaymentAmount.Size = new Size(420, 43);
            numPaymentAmount.TabIndex = 4;
            numPaymentAmount.ThousandsSeparator = true;
            numPaymentAmount.ValueChanged += numPaymentAmount_ValueChanged;
            // 
            // labelMethod
            // 
            labelMethod.AutoSize = true;
            labelMethod.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelMethod.Location = new Point(36, 267);
            labelMethod.Name = "labelMethod";
            labelMethod.Size = new Size(199, 32);
            labelMethod.TabIndex = 5;
            labelMethod.Text = "Payment Method:";
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.Font = new Font("Segoe UI", 15F);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "GCash", "Bank Transfer" });
            cmbPaymentMethod.Location = new Point(36, 306);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(420, 43);
            cmbPaymentMethod.TabIndex = 6;
            // 
            // labelChange
            // 
            labelChange.AutoSize = true;
            labelChange.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            labelChange.Location = new Point(36, 375);
            labelChange.Name = "labelChange";
            labelChange.Size = new Size(100, 32);
            labelChange.TabIndex = 7;
            labelChange.Text = "Change:";
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblChange.ForeColor = SystemColors.Highlight;
            lblChange.Location = new Point(318, 368);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(107, 41);
            lblChange.TabIndex = 8;
            lblChange.Text = "?0.00";
            // 
            // btnPay
            // 
            btnPay.BackColor = SystemColors.Highlight;
            btnPay.FlatAppearance.BorderSize = 0;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnPay.ForeColor = Color.White;
            btnPay.Location = new Point(36, 441);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(250, 54);
            btnPay.TabIndex = 9;
            btnPay.Text = "Complete Payment";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCancel.ForeColor = SystemColors.Highlight;
            btnCancel.Location = new Point(302, 441);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(154, 54);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // SalesPaymentForm
            // 
            AcceptButton = btnPay;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(510, 533);
            Controls.Add(btnCancel);
            Controls.Add(btnPay);
            Controls.Add(lblChange);
            Controls.Add(labelChange);
            Controls.Add(cmbPaymentMethod);
            Controls.Add(labelMethod);
            Controls.Add(numPaymentAmount);
            Controls.Add(labelPayment);
            Controls.Add(lblAmountDue);
            Controls.Add(labelAmountDue);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SalesPaymentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Complete Sales Order";
            cmbPaymentMethod.SelectedIndex = 0;
            ((System.ComponentModel.ISupportInitialize)numPaymentAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label labelAmountDue;
        private Label lblAmountDue;
        private Label labelPayment;
        private NumericUpDown numPaymentAmount;
        private Label labelMethod;
        private ComboBox cmbPaymentMethod;
        private Label labelChange;
        private Label lblChange;
        private Button btnPay;
        private Button btnCancel;
    }
}
