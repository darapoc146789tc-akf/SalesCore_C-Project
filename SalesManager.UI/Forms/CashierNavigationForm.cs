using SalesManager.Model;
using SalesManager.Util;
using SalesManager_Debug.UI;

namespace SalesManager.UI
{
    public partial class CashierNavigationForm : Form
    {
        private UserModel _currentUser;
        private List<Button> _drawerButtons;

        private Color _defaultButtonBackColor;
        private Color _pressedButtonBackColor;

        public CashierNavigationForm()
        {
            InitializeComponent();

            btnReturns.Image = new Bitmap(Properties.Resources.icon_discount, new Size(28, 28));

            _defaultButtonBackColor = SystemColors.Highlight;
            _pressedButtonBackColor = Color.FromArgb(0, 77, 138);
            _drawerButtons = new List<Button>();
            _currentUser = SessionUtil.Instance.CurrentUser;

            Text = $"SalesCore | {_currentUser.Role}";
            lblUsername.Text = _currentUser.FullName;
            lblRole.Text = _currentUser.Role;

            titleBar.CloseClicked += TitleBar_CloseClicked;

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            InitializeDrawerButtons();
            Workspace.Drawer(drawerPanel, panel1, _drawerButtons.OrderBy(b => b.Top).ToArray());
        }

        private void CashierDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardScreen();
        }

        private void InitializeDrawerButtons()
        {
            foreach (Control control in drawerPanel.Controls)
            {
                if (control is Button button && button.Name.StartsWith("btn"))
                {
                    _drawerButtons.Add(button);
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

            foreach (Button button in _drawerButtons)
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

        private void LoadDashboardScreen()
        {
            HighlightDrawerButton(btnDashboard);
            LoadScreen(new CashierDashboardControls());
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardScreen();
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new PointOfSalesControls());
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            HighlightDrawerButton(sender);
            LoadScreen(new ProductListingControls());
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
    }
}
