using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesOrdersControls : UserControl
    {
        private readonly SalesOrderController _salesOrderController;

        private List<SalesOrderModel> _orders = new List<SalesOrderModel>();

        public SalesOrdersControls()
        {
            InitializeComponent();
            _salesOrderController = new SalesOrderController();
            cmbStatus.SelectedIndex = 0;
        }

        private async void SalesOrdersControls_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadOrders();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales orders.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadOrders()
        {
            _orders = await _salesOrderController.GetOrdersAsync();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<SalesOrderModel> filtered = _orders;

            if (cmbStatus.SelectedIndex > 0)
            {
                filtered = filtered.Where(o => o.Status.Equals(cmbStatus.Text, StringComparison.OrdinalIgnoreCase));
            }

            string search = txtSearch.Text.Trim();
            if (search.Length > 0)
            {
                filtered = filtered.Where(o =>
                    o.OrderNumber.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || o.CustomerName.Contains(search, StringComparison.OrdinalIgnoreCase)
                    || o.CreatedBy.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            List<SalesOrderModel> rows = filtered.ToList();
            dgvOrders.DataSource = rows;

            if (dgvOrders.Columns["OrderID"] != null) dgvOrders.Columns["OrderID"].Visible = false;
            if (dgvOrders.Columns["SaleID"] != null) dgvOrders.Columns["SaleID"].Visible = false;
            if (dgvOrders.Columns["TaxAmount"] != null) dgvOrders.Columns["TaxAmount"].Visible = false;
            if (dgvOrders.Columns["IsPending"] != null) dgvOrders.Columns["IsPending"].Visible = false;

            if (dgvOrders.Columns["OrderNumber"] != null)
            {
                dgvOrders.Columns["OrderNumber"].HeaderText = "Order No.";
                dgvOrders.Columns["OrderNumber"].FillWeight = 85;
            }
            if (dgvOrders.Columns["OrderDate"] != null)
            {
                dgvOrders.Columns["OrderDate"].HeaderText = "Date";
                dgvOrders.Columns["OrderDate"].DefaultCellStyle.Format = "MMM d, yyyy h:mm tt";
                dgvOrders.Columns["OrderDate"].FillWeight = 120;
            }
            if (dgvOrders.Columns["CustomerName"] != null)
            {
                dgvOrders.Columns["CustomerName"].HeaderText = "Customer";
                dgvOrders.Columns["CustomerName"].FillWeight = 125;
            }
            if (dgvOrders.Columns["CreatedBy"] != null)
            {
                dgvOrders.Columns["CreatedBy"].HeaderText = "Cashier";
                dgvOrders.Columns["CreatedBy"].FillWeight = 115;
            }
            if (dgvOrders.Columns["Status"] != null) dgvOrders.Columns["Status"].FillWeight = 85;
            if (dgvOrders.Columns["TotalAmount"] != null)
            {
                dgvOrders.Columns["TotalAmount"].HeaderText = "Total";
                dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvOrders.Columns["TotalAmount"].FillWeight = 75;
            }
            if (dgvOrders.Columns["ItemCount"] != null)
            {
                dgvOrders.Columns["ItemCount"].HeaderText = "Items";
                dgvOrders.Columns["ItemCount"].FillWeight = 50;
            }

            lblStatus.Text = $"{rows.Count} order{(rows.Count == 1 ? string.Empty : "s")}";
            lblPending.Text = $"{_orders.Count(o => o.IsPending)} pending";
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadOrders();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error searching sales orders.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbStatus.SelectedIndex = 0;

            try
            {
                await LoadOrders();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error refreshing sales orders.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnNewOrder_Click(object sender, EventArgs e)
        {
            using SalesOrderForm orderForm = new SalesOrderForm();
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                await LoadOrders();
            }
        }

        private async void btnCompleteOrder_Click(object sender, EventArgs e)
        {
            SalesOrderModel? order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Please select a pending sales order.", "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!order.IsPending)
            {
                MessageBox.Show("Only pending orders can be completed.", "Order Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using SalesPaymentForm paymentForm = new SalesPaymentForm(order.TotalAmount, "Complete Sales Order");
            if (paymentForm.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                (int saleID, decimal total, decimal change) = await _salesOrderController.CompleteOrderAsync(
                    order.OrderID, paymentForm.PaymentAmount, paymentForm.PaymentMethod);

                await LoggerUtil.Instance.LogInfoAsync(
                    $"Sales order {order.OrderNumber} completed as sale {saleID} by user {SessionUtil.Instance.CurrentUser.UserID}.");

                MessageBox.Show(
                    $"Order {order.OrderNumber} completed.\n\nSale ID: {saleID}\nTotal: {total:C2}\nChange: {change:C2}",
                    "Order Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CrystalReportLauncher.Open(saleID);
                await LoadOrders();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Order completion rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error completing sales order.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCancelOrder_Click(object sender, EventArgs e)
        {
            SalesOrderModel? order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Please select a sales order.", "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show(
                    $"Cancel order {order.OrderNumber}?",
                    "Cancel Order",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                await _salesOrderController.CancelOrderAsync(order.OrderID);
                await LoggerUtil.Instance.LogInfoAsync($"Sales order {order.OrderNumber} cancelled.");
                await LoadOrders();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Order cancellation rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error cancelling sales order.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewItems_Click(object sender, EventArgs e)
        {
            ShowOrderItems();
        }

        private void dgvOrders_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ShowOrderItems();
            }
        }

        private void ShowOrderItems()
        {
            SalesOrderModel? order = GetSelectedOrder();
            if (order == null)
            {
                MessageBox.Show("Please select a sales order.", "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SalesOrderDetailsForm detailsForm = new SalesOrderDetailsForm(order);
            detailsForm.ShowDialog();
        }

        private SalesOrderModel? GetSelectedOrder()
        {
            return dgvOrders.CurrentRow?.DataBoundItem as SalesOrderModel;
        }
    }
}
