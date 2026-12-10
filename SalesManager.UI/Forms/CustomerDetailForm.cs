using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class CustomerDetailForm : Form
    {
        private readonly CustomerController _customerController;

        private readonly int _customerID;
        private readonly bool _isEditMode;

        public CustomerDetailForm()
        {
            InitializeComponent();

            _customerController = new CustomerController();
            Text = "Add Customer";
        }

        public CustomerDetailForm(int customerID) : this()
        {
            _customerID = customerID;
            _isEditMode = true;
            Text = "Edit Customer";
        }

        private async void CustomerDetailForm_Load(object sender, EventArgs e)
        {
            if (!_isEditMode)
            {
                return;
            }

            try
            {
                CustomerModel customer = await _customerController.GetCustomerByIdAsync(_customerID);

                txtFirstName.Text = customer.FirstName;
                txtLastName.Text = customer.LastName;
                txtPhone.Text = customer.Phone ?? string.Empty;
                txtEmail.Text = customer.Email ?? string.Empty;
                numLoyaltyPoints.Value = Math.Clamp(customer.LoyaltyPoints ?? 0, 0, (int)numLoyaltyPoints.Maximum);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Failed to load customer {_customerID}.");
                MessageBox.Show(ex.Message, "Error Loading Customer", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private async void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                CustomerModel customer = new CustomerModel
                {
                    CustomerID = _customerID,
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Phone = txtPhone.Text,
                    Email = txtEmail.Text,
                    LoyaltyPoints = (int)numLoyaltyPoints.Value
                };

                if (_isEditMode)
                {
                    await _customerController.EditCustomerAsync(customer);
                }
                else
                {
                    await _customerController.AddCustomerAsync(customer);
                }

                string action = _isEditMode ? "updated" : "added";
                MessageBox.Show($"Customer successfully {action}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Customer save rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Unexpected error saving customer.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCloseWindow_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
