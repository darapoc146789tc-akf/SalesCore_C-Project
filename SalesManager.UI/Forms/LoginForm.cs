using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Util;
using System.Reflection;

namespace SalesManager.UI
{
    public partial class LoginForm : Form
    {
        private readonly UserController _userRepository;

        private const int MAX_ATTEMPTS = 5;
        private int _loginAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
            _userRepository = new UserController();
            ShowVersion();

            lblUsernameHint.BringToFront();
            lblPasswordHint.BringToFront();

            MouseMove += ResetInactivityTimer;
            KeyDown += ResetInactivityTimer;
            txtUsername.KeyDown += ResetInactivityTimer;
            txtPassword.KeyDown += ResetInactivityTimer;
            cbShowPassword.Click += ResetInactivityTimer;
        }

        // The version comes from <Version> in SalesManager.UI.csproj. The SDK appends "+<commit>" to it, which is dropped here.
        public static string GetVersion()
        {
            string? version = Assembly.GetExecutingAssembly()
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
            return version?.Split('+')[0] ?? "unknown";
        }

        private void ShowVersion()
        {
            Label lblVersion = new Label
            {
                Text = $"Version {GetVersion()}",
                ForeColor = Color.FromArgb(226, 238, 255),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(34, panel1.Height - 48),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            panel1.Controls.Add(lblVersion);
            lblVersion.BringToFront();
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !cbShowPassword.Checked;
        }

        private void UsernameHint_Click(object? sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void PasswordHint_Click(object? sender, EventArgs e)
        {
            txtPassword.Focus();
        }

        private void txtUsername_TextChanged(object? sender, EventArgs e)
        {
            lblUsernameHint.Visible = txtUsername.Text.Length == 0;
        }

        private void txtPassword_TextChanged(object? sender, EventArgs e)
        {
            lblPasswordHint.Visible = txtPassword.Text.Length == 0;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            if (!btnLogin.Enabled) return;

            string username = txtUsername.Text.Trim();
            // Passwords are hashed exactly as typed; trimming would lock out passwords with edge spaces.
            string password = txtPassword.Text;

            if (username.Length == 0)
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password.Length == 0)
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                UserModel validatedUser = await _userRepository.AuthenticateAsync(username, password);
                _loginAttempts = 0;

                SessionUtil.Instance.SetLoggedInUser(validatedUser);
                await LoggerUtil.Instance.LogInfoAsync($"User '{validatedUser.Username}' logged in successfully as '{validatedUser.Role}'.");

                inactivityTimer.Stop();
                txtUsername.Clear();
                txtPassword.Clear();

                if (validatedUser.Role is Roles.Admin or Roles.Manager)
                {
                    using (AdminNavigationForm adminNavigationForm = new AdminNavigationForm())
                    {
                        Hide();
                        if (adminNavigationForm.ShowDialog() == DialogResult.OK)
                        {
                            Show();
                        }
                    }
                }
                else if (validatedUser.Role.Equals("Cashier"))
                {
                    using (CashierNavigationForm cashierNavigationForm = new CashierNavigationForm())
                    {
                        Hide();
                        if (cashierNavigationForm.ShowDialog() == DialogResult.OK)
                        {
                            Show();
                        }
                    }
                }
                else
                {
                    throw new InvalidOperationException("User role is not recognized.");
                }
            }
            catch (InvalidCredentialsException ex)
            {
                _loginAttempts++;
                txtPassword.Clear();

                await LoggerUtil.Instance.LogExceptionAsync(ex, "Login failed due to invalid credentials.");

                if (_loginAttempts >= MAX_ATTEMPTS)
                {
                    btnLogin.Enabled = false;
                    await LoggerUtil.Instance.LogInfoAsync($"Maximum login attempts reached for user '{username}'. Application closing.");

                    MessageBox.Show(
                        "Maximum login attempts reached (5 attempts). The application will now close for security reasons.",
                        "Security Alert: Locked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop
                    );
                    Application.Exit();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username or password. Please try again.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtPassword.Focus();
                }
            }
            catch (MissingCredentialsException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "An unexpected error occurred during login.");
                MessageBox.Show("An unexpected error occurred. See logs for details.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void Login_Load(object sender, EventArgs e)
        {
            await LoggerUtil.Instance.LogInfoAsync("Application has started.");
            inactivityTimer.Start();
            txtUsername.Focus();
        }

        private async void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            await LoggerUtil.Instance.LogInfoAsync("Application has closed.");
        }

        private async void inactivityTimer_Tick(object sender, EventArgs e)
        {
            inactivityTimer.Stop();
            MessageBox.Show("Login attempt timed out. The application will now close.", "Inactivity Timeout", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            await LoggerUtil.Instance.LogInfoAsync("Application closed due to inactivity timeout.");
            Application.Exit();
        }

        private void ResetInactivityTimer(object? sender, EventArgs e)
        {
            inactivityTimer.Stop();
            inactivityTimer.Start();
        }

        private void lblBrand_Click(object sender, EventArgs e)
        {

        }
    }
}
