using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesReturnsControls : UserControl
    {
        private readonly SalesHistoryController _salesHistoryController;

        private List<SalesReturnModel> _returns = new List<SalesReturnModel>();

        public SalesReturnsControls()
        {
            InitializeComponent();
            _salesHistoryController = new SalesHistoryController();

            var receipt = new Button
            {
                Text = "Receipt · Crystal", Size = btnViewSale.Size, Left = btnViewSale.Right + 12,
                Top = btnViewSale.Top, BackColor = btnViewDetails.BackColor, ForeColor = Color.White,
                Font = btnViewDetails.Font, FlatStyle = FlatStyle.Flat
            };
            receipt.Click += (_, _) => OpenReceipt();
            Controls.Add(receipt);
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;
            cmbMethodFilter.SelectedIndex = 0;
        }

        private async void SalesReturnsControls_Load(object sender, EventArgs e)
        {
            await LoadReturns();
        }

        private async Task LoadReturns()
        {
            try
            {
                List<SalesReturnModel> returns = await _salesHistoryController.GetReturnsAsync(
                    dtpFromDate.Value.Date, dtpToDate.Value.Date, txtSearch.Text);

                _returns = returns;
                ApplyFilter();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Sales returns filter rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Returns & Refunds", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales returns.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyFilter()
        {
            IEnumerable<SalesReturnModel> filtered = _returns;

            if (cmbMethodFilter.SelectedIndex > 0)
            {
                filtered = filtered.Where(r => r.RefundMethod.Equals(cmbMethodFilter.Text, StringComparison.OrdinalIgnoreCase));
            }

            List<SalesReturnModel> rows = filtered.ToList();
            dgvReturns.DataSource = rows;

            if (dgvReturns.Columns["ReturnID"] != null) dgvReturns.Columns["ReturnID"].Visible = false;
            if (dgvReturns.Columns["SaleID"] != null) dgvReturns.Columns["SaleID"].Visible = false;

            if (dgvReturns.Columns["ReturnNumber"] != null)
            {
                dgvReturns.Columns["ReturnNumber"].HeaderText = "Return No.";
                dgvReturns.Columns["ReturnNumber"].FillWeight = 105;
            }
            if (dgvReturns.Columns["ReturnDate"] != null)
            {
                dgvReturns.Columns["ReturnDate"].HeaderText = "Date";
                dgvReturns.Columns["ReturnDate"].DefaultCellStyle.Format = "MMM d, yyyy";
                dgvReturns.Columns["ReturnDate"].FillWeight = 105;
            }
            if (dgvReturns.Columns["InvoiceNumber"] != null)
            {
                dgvReturns.Columns["InvoiceNumber"].HeaderText = "Invoice No.";
                dgvReturns.Columns["InvoiceNumber"].FillWeight = 85;
            }
            if (dgvReturns.Columns["CustomerName"] != null)
            {
                dgvReturns.Columns["CustomerName"].HeaderText = "Customer";
                dgvReturns.Columns["CustomerName"].FillWeight = 110;
            }
            if (dgvReturns.Columns["ItemCount"] != null)
            {
                dgvReturns.Columns["ItemCount"].HeaderText = "Items";
                dgvReturns.Columns["ItemCount"].FillWeight = 45;
            }
            if (dgvReturns.Columns["RefundAmount"] != null)
            {
                dgvReturns.Columns["RefundAmount"].HeaderText = "Refund";
                dgvReturns.Columns["RefundAmount"].DefaultCellStyle.Format = "C2";
                dgvReturns.Columns["RefundAmount"].FillWeight = 75;
            }
            if (dgvReturns.Columns["RefundMethod"] != null)
            {
                dgvReturns.Columns["RefundMethod"].HeaderText = "Method";
                dgvReturns.Columns["RefundMethod"].FillWeight = 65;
            }
            if (dgvReturns.Columns["ProcessedBy"] != null) dgvReturns.Columns["ProcessedBy"].FillWeight = 105;
            if (dgvReturns.Columns["Reason"] != null) dgvReturns.Columns["Reason"].FillWeight = 125;

            lblSummary.Text = $"{rows.Count} return{(rows.Count == 1 ? string.Empty : "s")} | {rows.Sum(r => r.RefundAmount):C2} refunded";
        }

        private void cmbMethodFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadReturns();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dtpFromDate.Value = DateTime.Today.AddDays(-30);
            dtpToDate.Value = DateTime.Today;
            cmbMethodFilter.SelectedIndex = 0;
            await LoadReturns();
        }

        private async void btnViewDetails_Click(object sender, EventArgs e)
        {
            SalesReturnModel? selected = dgvReturns.CurrentRow?.DataBoundItem as SalesReturnModel;
            if (selected == null)
            {
                MessageBox.Show("Please select a return.", "Returns & Refunds", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SalesReturnDetailsForm detailsForm = new SalesReturnDetailsForm(selected);
            detailsForm.ShowDialog();
            await Task.CompletedTask;
        }

        private void dgvReturns_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) OpenReceipt();
        }

        private void OpenReceipt()
        {
            if (dgvReturns.CurrentRow?.DataBoundItem is SalesReturnModel row)
                CrystalReportLauncher.OpenRefund(row.ReturnID);
        }

        private void btnViewSale_Click(object sender, EventArgs e)
        {
            if (dgvReturns.CurrentRow?.DataBoundItem is SalesReturnModel row)
                CrystalReportLauncher.Open(row.SaleID);
        }
    }
}
