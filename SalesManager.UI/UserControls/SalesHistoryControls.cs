using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesHistoryControls : UserControl
    {
        private readonly SalesHistoryController _salesHistoryController;

        private List<SalesHistoryItemModel> _history = new List<SalesHistoryItemModel>();

        public SalesHistoryControls()
        {
            InitializeComponent();
            _salesHistoryController = new SalesHistoryController();

            btnVoid.Visible = btnReturn.Visible = Roles.CanReverseSales(SessionUtil.Instance.RequireLogin().Role);
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;
            cmbStatusFilter.SelectedIndex = 0;
        }

        private async void SalesHistoryControls_Load(object sender, EventArgs e)
        {
            await LoadHistory();
        }

        private async Task LoadHistory()
        {
            try
            {
                List<SalesHistoryItemModel> history = await _salesHistoryController.GetHistoryAsync(
                    dtpFromDate.Value.Date, dtpToDate.Value.Date, txtSearch.Text);

                _history = history;
                ApplyFilter();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Sales history filter rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Sales History", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales history.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<SalesHistoryItemModel> filtered = _history;

            if (cmbStatusFilter.SelectedIndex > 0)
            {
                filtered = filtered.Where(h => h.Status.Equals(cmbStatusFilter.Text, StringComparison.OrdinalIgnoreCase));
            }

            List<SalesHistoryItemModel> rows = filtered.ToList();
            dgvSales.DataSource = rows;

            if (dgvSales.Columns["SaleID"] != null) dgvSales.Columns["SaleID"].Visible = false;
            if (dgvSales.Columns["TaxRate"] != null) dgvSales.Columns["TaxRate"].Visible = false;
            if (dgvSales.Columns["TaxAmount"] != null) dgvSales.Columns["TaxAmount"].Visible = false;
            if (dgvSales.Columns["PaymentAmount"] != null) dgvSales.Columns["PaymentAmount"].Visible = false;
            if (dgvSales.Columns["ChangeDue"] != null) dgvSales.Columns["ChangeDue"].Visible = false;

            if (dgvSales.Columns["InvoiceNumber"] != null)
            {
                dgvSales.Columns["InvoiceNumber"].HeaderText = "Invoice No.";
                dgvSales.Columns["InvoiceNumber"].FillWeight = 100;
            }
            if (dgvSales.Columns["SaleDate"] != null)
            {
                dgvSales.Columns["SaleDate"].HeaderText = "Date";
                dgvSales.Columns["SaleDate"].DefaultCellStyle.Format = "MMM d, yyyy";
                dgvSales.Columns["SaleDate"].FillWeight = 110;
            }
            if (dgvSales.Columns["CustomerName"] != null)
            {
                dgvSales.Columns["CustomerName"].HeaderText = "Customer";
                dgvSales.Columns["CustomerName"].FillWeight = 120;
            }
            if (dgvSales.Columns["Cashier"] != null) dgvSales.Columns["Cashier"].FillWeight = 105;
            if (dgvSales.Columns["PaymentMethod"] != null)
            {
                dgvSales.Columns["PaymentMethod"].HeaderText = "Payment";
                dgvSales.Columns["PaymentMethod"].FillWeight = 75;
            }
            if (dgvSales.Columns["ItemCount"] != null)
            {
                dgvSales.Columns["ItemCount"].HeaderText = "Items";
                dgvSales.Columns["ItemCount"].FillWeight = 45;
            }
            if (dgvSales.Columns["TotalAmount"] != null)
            {
                dgvSales.Columns["TotalAmount"].HeaderText = "Total";
                dgvSales.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvSales.Columns["TotalAmount"].FillWeight = 70;
            }
            if (dgvSales.Columns["RefundedAmount"] != null)
            {
                dgvSales.Columns["RefundedAmount"].HeaderText = "Refunded";
                dgvSales.Columns["RefundedAmount"].DefaultCellStyle.Format = "C2";
                dgvSales.Columns["RefundedAmount"].FillWeight = 70;
            }
            if (dgvSales.Columns["NetAmount"] != null)
            {
                dgvSales.Columns["NetAmount"].HeaderText = "Net";
                dgvSales.Columns["NetAmount"].DefaultCellStyle.Format = "C2";
                dgvSales.Columns["NetAmount"].FillWeight = 70;
            }
            if (dgvSales.Columns["Status"] != null) dgvSales.Columns["Status"].FillWeight = 130;

            lblStatus.Text = $"{rows.Count} sale{(rows.Count == 1 ? string.Empty : "s")}";
            lblRefunds.Text = $"{rows.Sum(h => h.RefundedAmount):C2} refunded";
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadHistory();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;
            cmbStatusFilter.SelectedIndex = 0;
            await LoadHistory();
        }

        private void dgvSales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnCrystalReport_Click(sender, e);
        }

        private void btnVoid_Click(object sender, EventArgs e) => ReverseSale(true);
        private void btnReturn_Click(object sender, EventArgs e) => ReverseSale(false);

        private async void ReverseSale(bool isVoid)
        {
            SalesHistoryItemModel? selected = dgvSales.CurrentRow?.DataBoundItem as SalesHistoryItemModel;
            if (selected == null)
            {
                MessageBox.Show("Please select a sale to return.", "Sales History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (isVoid && selected.Status != "Completed")
            {
                MessageBox.Show("Only a sale with no previous returns can be voided.", "Void Sale");
                return;
            }
            if (selected.Status is "Voided" or "Refunded")
            {
                MessageBox.Show("This sale has already been fully refunded.", "Sales Return", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SalesReturnForm returnForm = new SalesReturnForm(selected.SaleID, isVoid);
            if (returnForm.ShowDialog() == DialogResult.OK)
            {
                await LoadHistory();
            }
        }

        // SAP Crystal Reports only runs on .NET Framework, so the Crystal
        // version of a sale's report opens in a small companion viewer
        // (SalesManager.CrystalViewer) placed next to this app. The viewer
        // re-checks that a cashier only opens their own sales.
        private void btnCrystalReport_Click(object sender, EventArgs e)
        {
            SalesHistoryItemModel? selected = dgvSales.CurrentRow?.DataBoundItem as SalesHistoryItemModel;
            if (selected == null && dgvSales.SelectedRows.Count > 0)
                selected = dgvSales.SelectedRows[0].DataBoundItem as SalesHistoryItemModel;
            if (selected == null)
            {
                MessageBox.Show("Please select a sale.", "Sales History", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CrystalReportLauncher.Open(selected.SaleID);
        }
    }
}
