namespace SalesManager.UI
{
    partial class CustomerManagementControls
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            label1 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            cmbFilter = new ComboBox();
            btnSearch = new Button();
            btnClear = new Button();
            btnRefresh = new Button();
            tblCustomers = new DataGridView();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)tblCustomers).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold);
            labelTitle.ForeColor = SystemColors.Highlight;
            labelTitle.Location = new Point(56, 38);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(414, 54);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Customer Management";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(56, 120);
            label1.Name = "label1";
            label1.Size = new Size(227, 38);
            label1.TabIndex = 1;
            label1.Text = "Search Customer:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 18F);
            txtSearch.Location = new Point(56, 167);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(500, 47);
            txtSearch.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Highlight;
            label2.Location = new Point(590, 120);
            label2.Name = "label2";
            label2.Size = new Size(147, 38);
            label2.TabIndex = 3;
            label2.Text = "Search By:";
            // 
            // cmbFilter
            // 
            cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFilter.Font = new Font("Segoe UI", 18.2F);
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Items.AddRange(new object[] { "Name", "Phone", "Email" });
            cmbFilter.Location = new Point(590, 165);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(220, 49);
            cmbFilter.TabIndex = 4;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.Highlight;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(840, 165);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(150, 48);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.White;
            btnClear.FlatAppearance.BorderColor = SystemColors.Highlight;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnClear.ForeColor = SystemColors.Highlight;
            btnClear.Location = new Point(1010, 165);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 48);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnRefresh.ForeColor = SystemColors.Highlight;
            btnRefresh.Location = new Point(1150, 165);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 48);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // tblCustomers
            // 
            tblCustomers.AllowUserToAddRows = false;
            tblCustomers.AllowUserToDeleteRows = false;
            tblCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tblCustomers.BackgroundColor = SystemColors.Control;
            tblCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tblCustomers.Location = new Point(56, 245);
            tblCustomers.MultiSelect = false;
            tblCustomers.Name = "tblCustomers";
            tblCustomers.ReadOnly = true;
            tblCustomers.RowHeadersVisible = false;
            tblCustomers.RowHeadersWidth = 51;
            tblCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tblCustomers.Size = new Size(1435, 580);
            tblCustomers.TabIndex = 8;
            tblCustomers.CellDoubleClick += tblCustomers_CellDoubleClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.Highlight;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(56, 862);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(208, 48);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add Customer";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.Highlight;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(279, 862);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(208, 48);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "Edit Customer";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.OrangeRed;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(502, 862);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(208, 48);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete Customer";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F);
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Location = new Point(56, 935);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(126, 28);
            lblStatus.TabIndex = 12;
            lblStatus.Text = "0 customers";
            // 
            // CustomerManagementControls
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblStatus);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(tblCustomers);
            Controls.Add(btnRefresh);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(cmbFilter);
            Controls.Add(label2);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Controls.Add(labelTitle);
            Name = "CustomerManagementControls";
            Size = new Size(1547, 1080);
            Load += CustomerManagementControls_Load;
            ((System.ComponentModel.ISupportInitialize)tblCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label label1;
        private TextBox txtSearch;
        private Label label2;
        private ComboBox cmbFilter;
        private Button btnSearch;
        private Button btnClear;
        private Button btnRefresh;
        private DataGridView tblCustomers;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Label lblStatus;
    }
}
