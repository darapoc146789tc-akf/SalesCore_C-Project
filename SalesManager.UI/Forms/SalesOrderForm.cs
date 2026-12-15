using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Model.Product;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesOrderForm : Form
    {
        private readonly SalesOrderController _salesOrderController;
        private readonly CustomerController _customerController;

        private readonly List<SalesOrderDraftItemModel> _items;

        public SalesOrderForm()
        {
            InitializeComponent();

            _salesOrderController = new SalesOrderController();
            _customerController = new CustomerController();
            _items = new List<SalesOrderDraftItemModel>();

            cmbProduct.DisplayMember = nameof(POSProductModel.DisplayLabel);
            cmbProduct.ValueMember = nameof(POSProductModel.VariantID);
            cmbCustomer.DisplayMember = nameof(CustomerModel.DisplayName);
            cmbCustomer.ValueMember = nameof(CustomerModel.CustomerID);

            // Let the user type to filter the (long) product list instead of scrolling through it.
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDown;
            cmbProduct.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbProduct.AutoCompleteSource = AutoCompleteSource.ListItems;

            txtNotes.MaxLength = 500;
        }

        private async void SalesOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadCustomers();
                await LoadProducts();
                RefreshItems();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales order form.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCustomers()
        {
            CustomerModel walkIn = await _customerController.GetWalkInCustomerAsync();
            List<CustomerModel> customers = await _customerController.GetCustomersAsync(includeWalkIn: false);
            customers.Insert(0, walkIn);

            cmbCustomer.DataSource = customers;
            cmbCustomer.SelectedIndex = 0;
        }

        private async Task LoadProducts()
        {
            List<POSProductModel> products = await _salesOrderController.GetAvailableProductsAsync();
            cmbProduct.DataSource = products;
            if (products.Count > 0)
            {
                cmbProduct.SelectedIndex = 0;
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem is not POSProductModel product)
            {
                MessageBox.Show("Please select a product.", "Add Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int quantity = (int)numQuantity.Value;
            decimal discount = numDiscount.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be at least 1.", "Add Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (quantity > product.StockQuantity)
            {
                MessageBox.Show($"Only {product.StockQuantity} × {product.SellingUnit} currently in stock.", "Add Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SalesOrderDraftItemModel? existing = _items.FirstOrDefault(i => i.VariantID == product.VariantID);
            if (existing != null)
            {
                if (existing.Quantity + quantity > product.StockQuantity)
                {
                    MessageBox.Show($"Only {product.StockQuantity} × {product.SellingUnit} currently in stock.", "Add Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                existing.Quantity += quantity;
                existing.Discount += discount;
                existing.LineTotal = Math.Max(0m, existing.Quantity * existing.UnitPrice - existing.Discount);
            }
            else
            {
                decimal lineTotal = Math.Max(0m, quantity * product.SellingPrice - discount);
                _items.Add(new SalesOrderDraftItemModel
                {
                    VariantID = product.VariantID,
                    ProductName = product.ProductName,
                    SKU = product.SKU,
                    UnitOfMeasure = product.UnitOfMeasure,
                    ContentUnit = product.ContentUnit,
                    UnitsPerPackage = product.UnitsPerPackage,
                    VariantDetails = $"{product.Size}, {product.Color}",
                    CurrentStock = product.StockQuantity,
                    Quantity = quantity,
                    UnitPrice = product.SellingPrice,
                    Discount = discount,
                    LineTotal = lineTotal
                });
            }

            numQuantity.Value = 1;
            numDiscount.Value = 0m;
            RefreshItems();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.CurrentRow?.DataBoundItem is SalesOrderDraftItemModel item)
            {
                _items.Remove(item);
                RefreshItems();
            }
        }

        private void RefreshItems()
        {
            dgvOrderItems.DataSource = null;
            dgvOrderItems.DataSource = _items.ToList();

            Workspace.FormatUnits(dgvOrderItems);
            if (dgvOrderItems.Columns["VariantID"] != null) dgvOrderItems.Columns["VariantID"].Visible = false;
            if (dgvOrderItems.Columns["CurrentStock"] != null) dgvOrderItems.Columns["CurrentStock"].Visible = false;
            if (dgvOrderItems.Columns["ProductName"] != null) dgvOrderItems.Columns["ProductName"].HeaderText = "Product";
            if (dgvOrderItems.Columns["VariantDetails"] != null) dgvOrderItems.Columns["VariantDetails"].HeaderText = "Variant";
            if (dgvOrderItems.Columns["UnitPrice"] != null) dgvOrderItems.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            if (dgvOrderItems.Columns["Discount"] != null) dgvOrderItems.Columns["Discount"].DefaultCellStyle.Format = "C2";
            if (dgvOrderItems.Columns["LineTotal"] != null)
            {
                dgvOrderItems.Columns["LineTotal"].HeaderText = "Line Total";
                dgvOrderItems.Columns["LineTotal"].DefaultCellStyle.Format = "C2";
            }

            lblSubtotal.Text = _salesOrderController.GetSubtotal(_items).ToString("C2");
            lblTax.Text = _salesOrderController.GetTaxAmount(_items).ToString("C2");
            lblTotal.Text = _salesOrderController.GetGrandTotal(_items).ToString("C2");
        }

        private async void btnSaveOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.SelectedItem is not CustomerModel customer)
                {
                    throw new InvalidOperationException("Please select a customer.");
                }

                int orderID = await _salesOrderController.CreateOrderAsync(customer.CustomerID, _items.ToList(), txtNotes.Text);
                await LoggerUtil.Instance.LogInfoAsync(
                    $"Sales order {orderID} created for customer {customer.CustomerID} by user {SessionUtil.Instance.CurrentUser.UserID}.");

                MessageBox.Show($"Sales order created successfully.\n\nOrder No.: SO-{orderID:000000}", "Order Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Sales order rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Sales Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error saving sales order.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
