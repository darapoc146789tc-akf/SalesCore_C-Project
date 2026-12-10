namespace SalesManager.UI
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbClose = new PictureBox();
            panel1 = new LoginBackgroundPanel();
            pbLogo = new PictureBox();
            lblBrand = new BrandTitle();
            lblTagline = new BrandSubtitle();
            lblLogin = new LoginHeading();
            panel2 = new LoginInputPanel();
            lblUsernameHint = new Label();
            pictureBox2 = new PictureBox();
            txtUsername = new TextBox();
            panel3 = new LoginInputPanel();
            lblPasswordHint = new Label();
            txtPassword = new TextBox();
            pictureBox3 = new PictureBox();
            cbShowPassword = new RoundedCheckBox();
            btnLogin = new GradientButton();
            inactivityTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbClose).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pbClose
            // 
            pbClose.BackColor = Color.Transparent;
            pbClose.Cursor = Cursors.Hand;
            pbClose.Image = Properties.Resources.close;
            pbClose.Location = new Point(1063, 20);
            pbClose.Name = "pbClose";
            pbClose.Size = new Size(30, 30);
            pbClose.SizeMode = PictureBoxSizeMode.Zoom;
            pbClose.TabIndex = 8;
            pbClose.TabStop = false;
            pbClose.Click += pbClose_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 252, 255);
            panel1.Controls.Add(pbLogo);
            panel1.Controls.Add(lblBrand);
            panel1.Controls.Add(lblTagline);
            panel1.Controls.Add(lblLogin);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(cbShowPassword);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(pbClose);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1117, 617);
            panel1.TabIndex = 0;
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.Transparent;
            pbLogo.Image = Properties.Resources.salesmanager;
            pbLogo.Location = new Point(157, 58);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(210, 210);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 0;
            pbLogo.TabStop = false;
            // 
            // lblBrand
            // 
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Arial Black", 30F);
            lblBrand.Location = new Point(2, 292);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(521, 70);
            lblBrand.TabIndex = 1;
            lblBrand.Click += lblBrand_Click;
            // 
            // lblTagline
            // 
            lblTagline.BackColor = Color.Transparent;
            lblTagline.Font = new Font("Segoe UI", 12.5F, FontStyle.Italic);
            lblTagline.Location = new Point(2, 372);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(521, 66);
            lblTagline.TabIndex = 2;
            // 
            // lblLogin
            // 
            lblLogin.BackColor = Color.Transparent;
            lblLogin.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            lblLogin.Location = new Point(600, 100);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new Size(460, 92);
            lblLogin.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(lblUsernameHint);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(txtUsername);
            panel2.Location = new Point(600, 218);
            panel2.Name = "panel2";
            panel2.Size = new Size(460, 62);
            panel2.TabIndex = 4;
            // 
            // lblUsernameHint
            // 
            lblUsernameHint.AutoSize = true;
            lblUsernameHint.BackColor = Color.White;
            lblUsernameHint.Cursor = Cursors.IBeam;
            lblUsernameHint.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameHint.ForeColor = Color.FromArgb(122, 135, 153);
            lblUsernameHint.Location = new Point(68, 16);
            lblUsernameHint.Name = "lblUsernameHint";
            lblUsernameHint.Size = new Size(142, 38);
            lblUsernameHint.TabIndex = 2;
            lblUsernameHint.Text = "Username";
            lblUsernameHint.Click += UsernameHint_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.White;
            pictureBox2.Image = Properties.Resources.icon_user;
            pictureBox2.Location = new Point(16, 14);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(32, 34);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.White;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.FromArgb(35, 45, 64);
            txtUsername.Location = new Point(62, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(378, 36);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Transparent;
            panel3.Controls.Add(lblPasswordHint);
            panel3.Controls.Add(txtPassword);
            panel3.Controls.Add(pictureBox3);
            panel3.Location = new Point(600, 296);
            panel3.Name = "panel3";
            panel3.Size = new Size(460, 62);
            panel3.TabIndex = 5;
            // 
            // lblPasswordHint
            // 
            lblPasswordHint.AutoSize = true;
            lblPasswordHint.BackColor = Color.White;
            lblPasswordHint.Cursor = Cursors.IBeam;
            lblPasswordHint.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPasswordHint.ForeColor = Color.FromArgb(122, 135, 153);
            lblPasswordHint.Location = new Point(68, 16);
            lblPasswordHint.Name = "lblPasswordHint";
            lblPasswordHint.Size = new Size(132, 38);
            lblPasswordHint.TabIndex = 2;
            lblPasswordHint.Text = "Password";
            lblPasswordHint.Click += PasswordHint_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = Color.FromArgb(35, 45, 64);
            txtPassword.Location = new Point(62, 12);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(378, 36);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.White;
            pictureBox3.Image = Properties.Resources.icon_key;
            pictureBox3.Location = new Point(16, 14);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(32, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // cbShowPassword
            // 
            cbShowPassword.BackColor = Color.Transparent;
            cbShowPassword.Font = new Font("Segoe UI", 10.5F);
            cbShowPassword.ForeColor = Color.FromArgb(31, 42, 68);
            cbShowPassword.Location = new Point(600, 374);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(210, 30);
            cbShowPassword.TabIndex = 6;
            cbShowPassword.Text = "Show Password";
            cbShowPassword.UseVisualStyleBackColor = false;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(600, 432);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(460, 72);
            btnLogin.TabIndex = 7;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // inactivityTimer
            // 
            inactivityTimer.Interval = 300000;
            inactivityTimer.Tick += inactivityTimer_Tick;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1117, 617);
            Controls.Add(panel1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            FormClosing += LoginForm_FormClosing;
            Load += Login_Load;
            ((System.ComponentModel.ISupportInitialize)pbClose).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox pbClose;
        private LoginBackgroundPanel panel1;
        private PictureBox pbLogo;
        private BrandTitle lblBrand;
        private BrandSubtitle lblTagline;
        private LoginHeading lblLogin;
        private LoginInputPanel panel2;
        private PictureBox pictureBox2;
        private TextBox txtUsername;
        private Label lblUsernameHint;
        private LoginInputPanel panel3;
        private TextBox txtPassword;
        private Label lblPasswordHint;
        private PictureBox pictureBox3;
        private RoundedCheckBox cbShowPassword;
        private GradientButton btnLogin;
        private System.Windows.Forms.Timer inactivityTimer;
    }
}
