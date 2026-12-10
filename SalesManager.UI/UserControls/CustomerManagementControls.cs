using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class CustomerManagementControls : UserControl
    {
        private readonly CustomerController _customerController;

        public CustomerManagementControls()
        {
            InitializeComponent();
            _customerController = new CustomerController();
            cmbFilter.SelectedIndex = 0;
        }

        private async void CustomerManagementControls_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCustomers();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Critical error during Customer Management screen initialization.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCustomers(List<CustomerModel>? searchedCustomers = null)
        {
            List<CustomerModel> customers = searchedCustomers ?? await _customerController.GetCustomersAsync();

            tblCustomers.DataSource = customers;
            tblCustomers.Columns["CustomerID"].HeaderText = "ID";
            tblCustomers.Columns["FirstName"].HeaderText = "First Name";
            tblCustomers.Columns["LastName"].HeaderText = "Last Name";
            tblCustomers.Columns["Phone"].HeaderText = "Phone";
            tblCustomers.Columns["Email"].HeaderText = "Email";
            tblCustomers.Columns["LoyaltyPoints"].HeaderText = "Loyalty Points";
            tblCustomers.Columns["CustomerID"].FillWeight = 40;
            tblCustomers.Columns["FirstName"].FillWeight = 100;
            tblCustomers.Columns["LastName"].FillWeight = 100;
            tblCustomers.Columns["Phone"].FillWeight = 90;
            tblCustomers.Columns["Email"].FillWeight = 160;
            tblCustomers.Columns["LoyaltyPoints"].FillWeight = 80;

            if (tblCustomers.Columns["FullName"] != null)
            {
                tblCustomers.Columns["FullName"].Visible = false;
            }

            if (tblCustomers.Columns["DisplayName"] != null)
            {
                tblCustomers.Columns["DisplayName"].Visible = false;
            }

            lblStatus.Text = $"{customers.Count} customer{(customers.Count == 1 ? string.Empty : "s")}";

            if (searchedCustomers != null && customers.Count == 0)
            {
                MessageBox.Show("No customers found matching your search criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                List<CustomerModel> customers = await _customerController.SearchCustomersAsync(txtSearch.Text, cmbFilter.Text);
                await LoadCustomers(customers);
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Customer search rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error searching customers.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbFilter.SelectedIndex = 0;
            await LoadCustomers();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadCustomers();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error refreshing customers.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            using (CustomerDetailForm customerDetailForm = new CustomerDetailForm())
            {
                if (customerDetailForm.ShowDialog() == DialogResult.OK)
                {
                    await LoadCustomers();
                }
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            await EditSelectedCustomer();
        }

        private async void tblCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                await EditSelectedCustomer();
            }
        }

        private async Task EditSelectedCustomer()
        {
            try
            {
                if (tblCustomers.CurrentRow == null)
                {
                    throw new InvalidOperationException("Please select a customer to edit.");
                }

                int customerID = tblCustomers.CurrentRow.Cells["CustomerID"].Value is int id ? id : -1;

                using (CustomerDetailForm customerDetailForm = new CustomerDetailForm(customerID))
                {
                    if (customerDetailForm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadCustomers();
                    }
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync(ioex.Message);
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error editing customer.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblCustomers.CurrentRow == null)
                {
                    throw new InvalidOperationException("Please select a customer to delete.");
                }

                int customerID = tblCustomers.CurrentRow.Cells["CustomerID"].Value is int id ? id : -1;
                string customerName = tblCustomers.CurrentRow.Cells["FirstName"].Value?.ToString() ?? "this customer";

                DialogResult confirmDeleteResult = MessageBox.Show(
                    $"Are you sure you want to delete {customerName}?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmDeleteResult == DialogResult.Yes)
                {
                    await _customerController.DeleteCustomerAsync(customerID);
                    MessageBox.Show("Customer deleted successfully.", "Delete Customer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync(ioex.Message);
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error deleting customer.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                await LoadCustomers();
            }
        }
    }
}
