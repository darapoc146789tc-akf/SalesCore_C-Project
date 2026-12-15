using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesOrderDetailsForm : Form
    {
        private readonly SalesOrderController _salesOrderController;
        private readonly SalesOrderModel _order;

        public SalesOrderDetailsForm(SalesOrderModel order)
        {
            InitializeComponent();

            _salesOrderController = new SalesOrderController();
            _order = order;

            lblOrderNumber.Text = order.OrderNumber;
            lblOrderDate.Text = order.OrderDate.ToString("g");
            lblCustomer.Text = order.CustomerName;
            lblCashier.Text = order.CreatedBy;
            lblStatus.Text = order.Status;
            lblTotal.Text = order.TotalAmount.ToString("C2");
        }

        private async void SalesOrderDetailsForm_Load(object sender, EventArgs e)
        {
            try
            {
                List<SalesOrderItemModel> items = await _salesOrderController.GetOrderItemsAsync(_order.OrderID);
                dgvItems.DataSource = items;
                Workspace.FormatUnits(dgvItems);

                if (dgvItems.Columns["OrderItemID"] != null) dgvItems.Columns["OrderItemID"].Visible = false;
                if (dgvItems.Columns["VariantID"] != null) dgvItems.Columns["VariantID"].Visible = false;
                if (dgvItems.Columns["ProductName"] != null) dgvItems.Columns["ProductName"].HeaderText = "Product";
                if (dgvItems.Columns["VariantDetails"] != null) dgvItems.Columns["VariantDetails"].HeaderText = "Variant";
                if (dgvItems.Columns["UnitPrice"] != null) dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                if (dgvItems.Columns["Discount"] != null) dgvItems.Columns["Discount"].DefaultCellStyle.Format = "C2";
                if (dgvItems.Columns["SubTotal"] != null)
                {
                    dgvItems.Columns["SubTotal"].HeaderText = "Line Total";
                    dgvItems.Columns["SubTotal"].DefaultCellStyle.Format = "C2";
                }
                if (dgvItems.Columns["LineTotal"] != null) dgvItems.Columns["LineTotal"].Visible = false;
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales order details.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
