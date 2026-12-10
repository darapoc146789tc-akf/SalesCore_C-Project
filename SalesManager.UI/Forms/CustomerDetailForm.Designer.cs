namespace SalesManager.UI
{
    partial class CustomerDetailForm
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
            labelTitle = new Label();
            labelFirstName = new Label();
            txtFirstName = new TextBox();
            labelLastName = new Label();
            txtLastName = new TextBox();
            labelPhone = new Label();
            txtPhone = new TextBox();
            labelEmail = new Label();
            txtEmail = new TextBox();
            labelLoyalty = new Label();
            numLoyaltyPoints = new NumericUpDown();
            btnSaveCustomer = new Button();
            btnCloseWindow = new Button();
            ((System.ComponentModel.ISupportInitialize)numLoyaltyPoints).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(55, 32);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(327, 50);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Customer Details";
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelFirstName.ForeColor = SystemColors.Highlight;
            labelFirstName.Location = new Point(55, 102);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(148, 38);
            labelFirstName.TabIndex = 1;
            labelFirstName.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(55, 148);
            txtFirstName.MaxLength = 50;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(366, 47);
            txtFirstName.TabIndex = 2;
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLastName.ForeColor = SystemColors.Highlight;
            labelLastName.Location = new Point(468, 102);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(146, 38);
            labelLastName.TabIndex = 3;
            labelLastName.Text = "Last Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(468, 148);
            txtLastName.MaxLength = 50;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(366, 47);
            txtLastName.TabIndex = 4;
            // 
            // labelPhone
            // 
            labelPhone.AutoSize = true;
            labelPhone.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPhone.ForeColor = SystemColors.Highlight;
            labelPhone.Location = new Point(55, 226);
            labelPhone.Name = "labelPhone";
            labelPhone.Size = new Size(104, 38);
            labelPhone.TabIndex = 5;
            labelPhone.Text = "Phone:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(55, 272);
            txtPhone.MaxLength = 15;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(366, 47);
            txtPhone.TabIndex = 6;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmail.ForeColor = SystemColors.Highlight;
            labelEmail.Location = new Point(468, 226);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(94, 38);
            labelEmail.TabIndex = 7;
            labelEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(468, 272);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(366, 47);
            txtEmail.TabIndex = 8;
            // 
            // labelLoyalty
            // 
            labelLoyalty.AutoSize = true;
            labelLoyalty.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelLoyalty.ForeColor = SystemColors.Highlight;
            labelLoyalty.Location = new Point(55, 350);
            labelLoyalty.Name = "labelLoyalty";
            labelLoyalty.Size = new Size(196, 38);
            labelLoyalty.TabIndex = 9;
            labelLoyalty.Text = "Loyalty Points:";
            // 
            // numLoyaltyPoints
            // 
            numLoyaltyPoints.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numLoyaltyPoints.Location = new Point(55, 396);
            numLoyaltyPoints.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numLoyaltyPoints.Name = "numLoyaltyPoints";
            numLoyaltyPoints.Size = new Size(220, 47);
            numLoyaltyPoints.TabIndex = 10;
            // 
            // btnSaveCustomer
            // 
            btnSaveCustomer.BackColor = SystemColors.Highlight;
            btnSaveCustomer.FlatAppearance.BorderSize = 0;
            btnSaveCustomer.FlatStyle = FlatStyle.Flat;
            btnSaveCustomer.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnSaveCustomer.ForeColor = Color.White;
            btnSaveCustomer.Location = new Point(55, 486);
            btnSaveCustomer.Name = "btnSaveCustomer";
            btnSaveCustomer.Size = new Size(208, 48);
            btnSaveCustomer.TabIndex = 11;
            btnSaveCustomer.Text = "Save Customer";
            btnSaveCustomer.UseVisualStyleBackColor = false;
            btnSaveCustomer.Click += btnSaveCustomer_Click;
            // 
            // btnCloseWindow
            // 
            btnCloseWindow.BackColor = Color.OrangeRed;
            btnCloseWindow.FlatAppearance.BorderSize = 0;
            btnCloseWindow.FlatStyle = FlatStyle.Flat;
            btnCloseWindow.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnCloseWindow.ForeColor = Color.White;
            btnCloseWindow.Location = new Point(288, 486);
            btnCloseWindow.Name = "btnCloseWindow";
            btnCloseWindow.Size = new Size(208, 48);
            btnCloseWindow.TabIndex = 12;
            btnCloseWindow.Text = "Close Window";
            btnCloseWindow.UseVisualStyleBackColor = false;
            btnCloseWindow.Click += btnCloseWindow_Click;
            // 
            // CustomerDetailForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(891, 566);
            Controls.Add(btnCloseWindow);
            Controls.Add(btnSaveCustomer);
            Controls.Add(numLoyaltyPoints);
            Controls.Add(labelLoyalty);
            Controls.Add(txtEmail);
            Controls.Add(labelEmail);
            Controls.Add(txtPhone);
            Controls.Add(labelPhone);
            Controls.Add(txtLastName);
            Controls.Add(labelLastName);
            Controls.Add(txtFirstName);
            Controls.Add(labelFirstName);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerDetailForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer Details";
            Load += CustomerDetailForm_Load;
            ((System.ComponentModel.ISupportInitialize)numLoyaltyPoints).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelFirstName;
        private TextBox txtFirstName;
        private Label labelLastName;
        private TextBox txtLastName;
        private Label labelPhone;
        private TextBox txtPhone;
        private Label labelEmail;
        private TextBox txtEmail;
        private Label labelLoyalty;
        private NumericUpDown numLoyaltyPoints;
        private Button btnSaveCustomer;
        private Button btnCloseWindow;
    }
}
