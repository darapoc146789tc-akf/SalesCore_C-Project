using SalesManager.Model;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class AdminNavigationForm : Form
    {
        private UserModel _currentUser;
        private List<Button> drawerButtons;

        private Color _defaultButtonBackColor;
        private Color _pressedButtonBackColor;

        public AdminNavigationForm()
        {
            InitializeComponent();

            btnReturns.Image = new Bitmap(Properties.Resources.icon_discount, new Size(28, 28));

            drawerButtons = new List<Button>();
            _defaultButtonBackColor = SystemColors.Highlight;
            _pressedButtonBackColor = Color.FromArgb(0, 77, 138);
            _currentUser = SessionUtil.Instance.CurrentUser;

            Text = $"SalesCore | {_currentUser.Role}";
            lblRole.Text = _currentUser.Role;
            lblUsername.Text = _currentUser.FullName;

            titleBar.CloseClicked += TitleBar_CloseClicked;

            InitializeDrawerButtons();
            Workspace.Drawer(drawerPanel, panel1, _currentUser.Role == Roles.Manager
                ? new[] { btnSalesHistory, btnReturns, btnLogout }
                : drawerButtons.OrderBy(b => b.Top).ToArray());
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            if (_currentUser.Role == Roles.Manager)
                btnSalesHistory_Click(btnSalesHistory, EventArgs.Empty);
            else
                LoadDashboardScreen();
        }

        private void InitializeDrawerButtons()
        {
            foreach (Control control in drawerPanel.Controls)
            {
                if (control is Button button && button.Name.StartsWith("btn"))
                {
                    drawerButtons.Add(button);
                }
            }
        }

        private void LoadDashboardScreen()
        {
            HighlightDrawerButton(btnDashboard);
            LoadScreen(new AdminDashboardControls());
        }

        private void LoadScreen(UserControl screen)
        {
            // Dispose the previous screen instead of leaking it on every navigation.
            foreach (Control oldScreen in contentPanel.Controls.Cast<Control>().ToArray())
            {
                oldScreen.Dispose();
            }

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(screen);
            screen.Dock = DockStyle.Fill;
            Workspace.Fit(screen);
            screen.BringToFront();
        }

        private void HighlightDrawerButton(object selectedButton)
        {
            if (selectedButton is not Button clickedButton)
            {
                return;
            }

            foreach (Button button in drawerButtons)
            {
                if (button == clickedButton)
                {
                    button.BackColor = _pressedButtonBackColor;
                }
                else
                {
                    button.BackColor = _defaultButtonBackColor;
                }
            }
        }

        private async void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult logoutResult = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (logoutResult == DialogResult.Yes)
            {
                await LoggerUtil.Instance.LogInfoAsync($"{_currentUser.Username} has logged out.");
                SessionUtil.Instance.Logout();

                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardScreen();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new ProductMaintenanceControls());
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new InventoryManagementControls());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new CustomerManagementControls());
        }

        private void btnSalesOrders_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new SalesOrdersControls());
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new SalesHistoryControls());
        }

        private void btnReturns_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new SalesReturnsControls());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new ReportsManagementControls());
        }

        private void TitleBar_CloseClicked(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void titleBar_Click(object sender, EventArgs e)
        {

        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
