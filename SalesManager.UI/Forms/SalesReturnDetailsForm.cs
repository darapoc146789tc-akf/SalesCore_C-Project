using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesReturnDetailsForm : Form
    {
        private readonly SalesHistoryController _salesHistoryController;
        private readonly SalesReturnModel _salesReturn;

        public SalesReturnDetailsForm(SalesReturnModel salesReturn)
        {
            InitializeComponent();

            _salesHistoryController = new SalesHistoryController();
            _salesReturn = salesReturn;

            lblReturnNumber.Text = salesReturn.ReturnNumber;
            lblReturnDate.Text = salesReturn.ReturnDate.ToString("g");
            lblInvoiceNumber.Text = salesReturn.InvoiceNumber;
            lblCustomer.Text = salesReturn.CustomerName;
            lblProcessedBy.Text = salesReturn.ProcessedBy;
            lblRefundAmount.Text = salesReturn.RefundAmount.ToString("C2");
            lblRefundMethod.Text = salesReturn.RefundMethod;
            lblReason.Text = salesReturn.Reason;
        }

        private async void SalesReturnDetailsForm_Load(object sender, EventArgs e)
        {
            try
            {
                List<SalesReturnItemModel> items = await _salesHistoryController.GetReturnItemsAsync(_salesReturn.ReturnID);
                dgvItems.DataSource = items;
                Workspace.FormatUnits(dgvItems);

                if (dgvItems.Columns["ReturnItemID"] != null) dgvItems.Columns["ReturnItemID"].Visible = false;
                if (dgvItems.Columns["SaleItemID"] != null) dgvItems.Columns["SaleItemID"].Visible = false;
                if (dgvItems.Columns["ProductName"] != null) dgvItems.Columns["ProductName"].HeaderText = "Product";
                if (dgvItems.Columns["VariantDetails"] != null) dgvItems.Columns["VariantDetails"].HeaderText = "Variant";
                if (dgvItems.Columns["UnitPrice"] != null) dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                if (dgvItems.Columns["RefundAmount"] != null) dgvItems.Columns["RefundAmount"].DefaultCellStyle.Format = "C2";
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales return details.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
