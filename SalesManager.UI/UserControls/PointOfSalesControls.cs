using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Model.Product;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class PointOfSalesControls : UserControl
    {
        private readonly SalesController _salesController;
        private readonly CustomerController _customerController;

        private UserModel _currentUser;
        // Sale finalized from this POS screen, so the Crystal Report button can
        // reopen its report without going through Sales History.
        private int? _lastFinalizedSaleId;

        private BindingSource _cartBindingSource;

        public PointOfSalesControls()
        {
            InitializeComponent();
            timeTrackerTimer.Start();

            cmbFilter.SelectedIndex = 0;
            cmbPaymentMethod.SelectedIndex = 0;

            lblSubtotal.Text = 0m.ToString("C2");
            lblDiscount.Text = 0m.ToString("C2");
            lblTax.Text = 0m.ToString("C2");
            lblPayment.Text = 0m.ToString("C2");
            lblChange.Text = 0m.ToString("C2");
            lblGrandTotal.Text = 0m.ToString("C2");

            _currentUser = SessionUtil.Instance.CurrentUser;
            _salesController = new SalesController();
            _customerController = new CustomerController();

            _cartBindingSource = new BindingSource();
            _cartBindingSource.DataSource = _salesController.CartItems;

            tblSalesCart.DataSource = _cartBindingSource;
            tblSalesCart.AllowUserToAddRows = false;

            tblSalesCart.Columns["CurrentStock"].Visible = false;
            tblSalesCart.Columns["VariantID"].Visible = false;

            tblSalesCart.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            tblSalesCart.Columns["Discount"].DefaultCellStyle.Format = "C2";
            tblSalesCart.Columns["LineTotal"].DefaultCellStyle.Format = "C2";

            tblSalesCart.Columns["ProductName"].HeaderText = "Product Name";
            tblSalesCart.Columns["UnitPrice"].HeaderText = "Unit Price";
            tblSalesCart.Columns["LineTotal"].HeaderText = "Line Total";

            tblSalesCart.Columns["ProductName"].FillWeight = 180;
            tblSalesCart.Columns["SKU"].FillWeight = 70;
            tblSalesCart.Columns["Size"].FillWeight = 50;
            tblSalesCart.Columns["Color"].FillWeight = 60;
            tblSalesCart.Columns["Quantity"].FillWeight = 60;
            tblSalesCart.Columns["UnitPrice"].FillWeight = 75;
            tblSalesCart.Columns["Discount"].FillWeight = 70;
            tblSalesCart.Columns["LineTotal"].FillWeight = 80;

            btnClear.Click += (_, _) =>
            {
                txtSearch.Clear();
                cmbFilter.SelectedIndex = 0;
                btnRefresh.PerformClick();
            };
            btnCrystalReport.Enabled = false;
            btnCrystalReport.Text = "Last invoice · Crystal";
        }

        private async void POSControls_Load(object sender, EventArgs e)
        {
            try
            {
                lblCurrentCashierName.Text = _currentUser.FullName;
                lblDate.Text = DateTime.Now.ToString("MM-dd-yyyy");
                lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
                await LoadCustomers();
                await LoadAvailableProducts();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error during POS startup");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCustomers()
        {
            CustomerModel walkInCustomer = await _customerController.GetWalkInCustomerAsync();
            List<CustomerModel> customers = await _customerController.GetCustomersAsync(includeWalkIn: false);
            customers.Insert(0, walkInCustomer);

            cmbCustomer.DataSource = customers;
            cmbCustomer.DisplayMember = nameof(CustomerModel.DisplayName);
            cmbCustomer.ValueMember = nameof(CustomerModel.CustomerID);
            cmbCustomer.SelectedIndex = 0;
        }

        private async Task LoadAvailableProducts(List<POSProductModel>? searchedProducts = null)
        {
            List<POSProductModel> availableProducts = searchedProducts ?? await _salesController.GetAvailableProductsAsync();
            tblAvailableProducts.DataSource = availableProducts;
            tblAvailableProducts.Columns["ProductID"].Visible = false;
            tblAvailableProducts.Columns["VariantID"].Visible = false;
            if (tblAvailableProducts.Columns["Category"] != null)
            {
                tblAvailableProducts.Columns["Category"].Visible = false;
            }
            tblAvailableProducts.Columns["SellingPrice"].HeaderText = "Unit Price";
            tblAvailableProducts.Columns["StockQuantity"].HeaderText = "Stock";
            tblAvailableProducts.Columns["ProductName"].HeaderText = "Product Name";
            tblAvailableProducts.Columns["SellingPrice"].DefaultCellStyle.Format = "C2";

            tblAvailableProducts.Columns["ProductName"].FillWeight = 200;
            tblAvailableProducts.Columns["SKU"].FillWeight = 80;
            tblAvailableProducts.Columns["Size"].FillWeight = 55;
            tblAvailableProducts.Columns["Color"].FillWeight = 70;
            tblAvailableProducts.Columns["SellingPrice"].FillWeight = 80;
            tblAvailableProducts.Columns["StockQuantity"].FillWeight = 55;
        }

        private async void btnAddItem_Click(object sender, EventArgs e)
        {
            if (tblAvailableProducts.CurrentRow == null) return;

            try
            {
                POSProductModel selectedProduct = (POSProductModel)tblAvailableProducts.CurrentRow.DataBoundItem;
                _salesController.AddItemToCart(selectedProduct);
                RefreshCart();
            }
            catch (InvalidOperationException ex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Stock Warning: {ex.Message}");
                MessageBox.Show(ex.Message, "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error adding item to cart");
                MessageBox.Show($"Error adding item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCart()
        {
            _cartBindingSource.ResetBindings(false);

            lblGrandTotal.Text = _salesController.GetGrandTotal().ToString("C2");

            RefreshCheckoutUI();
        }

        public void RefreshCheckoutUI()
        {
            lblTotalItems.Text = _salesController.GetTotalItems().ToString();
            lblDiscount.Text = _salesController.GetTotalDiscount().ToString("C2");
            lblSubtotal.Text = _salesController.GetSubTotal().ToString("C2");
            lblTax.Text = _salesController.GetTaxAmount().ToString("C2");
            lblPayment.Text = _salesController.PaymentAmount.ToString("C2");
            lblChange.Text = _salesController.GetChangeDue().ToString("C2");
        }

        private async void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult voidItemResult = MessageBox.Show
                (
                    "Are you sure you want to remove the selected item from the cart?",
                    "Confirm Remove Item",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (voidItemResult == DialogResult.Yes)
                {
                    int selectedVariantID = await GetSelectedCartVariantId();
                    _salesController.RemoveItemFromCart(selectedVariantID);
                    RefreshCart();
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid Operation: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error removing item from cart");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnApplyPayment_Click(object sender, EventArgs e)
        {
            try
            {
                Image paymentFormIcon = Properties.Resources.icon_payment;
                string title = "Enter Payment (₱):";
                string buttonText = "Save";

                using (PointOfSaleInputForm paymentInputForm = new PointOfSaleInputForm(paymentFormIcon, title, buttonText))
                {
                    paymentInputForm.InputValue = _salesController.PaymentAmount.ToString("F2");

                    if (paymentInputForm.ShowDialog() == DialogResult.OK)
                    {
                        if (!decimal.TryParse(paymentInputForm.InputValue, out decimal paymentAmount))
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Invalid payment input: '{paymentInputForm.InputValue}'");
                            throw new InvalidOperationException("Invalid input. Please enter a valid monetary amount for payment.");
                        }

                        if (paymentAmount <= 0)
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Payment amount too low: {paymentAmount}");
                            throw new InvalidOperationException("Please enter a valid monetary amount for payment.");
                        }

                        _salesController.PaymentAmount = paymentAmount;
                        RefreshCheckoutUI();

                        await LoggerUtil.Instance.LogInfoAsync($"Payment of {paymentAmount:C2} applied.");
                    }
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid Operation: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error applying payment");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnApplyDiscount_Click(object sender, EventArgs e)
        {
            try
            {
                List<int> selectedVariantIDs = await GetSelectedCartVariantIds();

                if (!selectedVariantIDs.Any())
                {
                    throw new InvalidOperationException("No item(s) selected in the cart to apply a discount to.");
                }

                Image discountFormIcon = Properties.Resources.icon_discount;

                string title = "Enter Discount (₱):";
                string buttonText = "Save";

                using (PointOfSaleInputForm discountInputForm = new PointOfSaleInputForm(discountFormIcon, title, buttonText))
                {
                    if (selectedVariantIDs.Count == 1)
                    {
                        int singleVariantID = selectedVariantIDs.First();
                        discountInputForm.InputValue = _salesController.CartItems
                            .FirstOrDefault(i => i.VariantID == singleVariantID)?.Discount.ToString("F2") ?? "0.00";
                    }
                    else
                    {
                        discountInputForm.InputValue = "0.00";
                    }

                    if (discountInputForm.ShowDialog() == DialogResult.OK)
                    {
                        if (!decimal.TryParse(discountInputForm.InputValue, out decimal discountValue))
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Invalid discount input: '{discountInputForm.InputValue}'");
                            throw new InvalidOperationException("Invalid input. Please enter a valid monetary amount for the discount (e.g., 5.00).");
                        }

                        if (discountValue < 0)
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Discount value too low: {discountValue}");
                            throw new InvalidOperationException("Discount amount must be zero or a positive value.");
                        }

                        _salesController.ApplyBulkDiscountToSelectedItems(selectedVariantIDs, discountValue);
                        RefreshCart();
                    }
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid Operation (Apply Discount): {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Unexpected error applying item discount.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdateQuantity_Click(object sender, EventArgs e)
        {
            try
            {
                List<int> selectedVariantIDs = await GetSelectedCartVariantIds();

                if (!selectedVariantIDs.Any())
                {
                    throw new InvalidOperationException("No item(s) selected in the cart to update the quantity.");
                }

                Image quantityFormIcon = Properties.Resources.icon_quantity;

                string title = selectedVariantIDs.Count == 1
                    ? "Qty: " + _salesController.CartItems.First(i => i.VariantID == selectedVariantIDs[0]).SellingUnit
                    : "Qty per selling unit:";
                string buttonText = "Save";

                using (PointOfSaleInputForm quantityInputForm = new PointOfSaleInputForm(quantityFormIcon, title, buttonText))
                {
                    if (selectedVariantIDs.Count == 1)
                    {
                        int singleVariantID = selectedVariantIDs.First();
                        quantityInputForm.InputValue = _salesController.CartItems
                            .FirstOrDefault(i => i.VariantID == singleVariantID)?.Quantity.ToString() ?? "1";
                    }
                    else
                    {
                        quantityInputForm.InputValue = "1";
                    }

                    if (quantityInputForm.ShowDialog() == DialogResult.OK)
                    {
                        if (!int.TryParse(quantityInputForm.InputValue, out int quantityValue))
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Invalid quantity input: '{quantityInputForm.InputValue}'");
                            throw new InvalidOperationException("Invalid input. Please enter a whole number for the quantity.");
                        }

                        if (quantityValue <= 0)
                        {
                            await LoggerUtil.Instance.LogWarningAsync($"Quantity update failed: Value must be greater than zero. Value: {quantityValue}");
                            throw new InvalidOperationException("Please enter a valid quantity greater than zero.");
                        }

                        _salesController.UpdateBulkItemQuantity(selectedVariantIDs, quantityValue);
                        RefreshCart();
                    }
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid Operation (Update Quantity): {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Unexpected error updating item quantity.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFinalizeSale_Click(object sender, EventArgs e)
        {
            btnFinalizeSale.Enabled = false;
            try
            {
                if (!_salesController.CartItems.Any())
                {
                    await LoggerUtil.Instance.LogWarningAsync("Finalize sale failed: Cart is empty.");
                    throw new InvalidOperationException("Cannot finalize sale. Please ensure there are items in the cart.");
                }

                decimal paymentAmount = _salesController.PaymentAmount;
                decimal grandTotal = _salesController.GetGrandTotal();

                if (paymentAmount < grandTotal)
                {
                    await LoggerUtil.Instance.LogWarningAsync($"Finalize sale failed: Insufficient payment. Total: {grandTotal:C2}, Paid: {paymentAmount:C2}.");
                    throw new InvalidOperationException("Insufficient payment amount. Please ensure the payment covers the total amount due.");
                }

                DialogResult finalizeSaleResult = MessageBox.Show("Are you sure you want to finalize the sale?", "Confirm Finalize Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (finalizeSaleResult == DialogResult.Yes)
                {
                    CustomerModel walkInCustomer = await _customerController.GetWalkInCustomerAsync();
                    CustomerModel selectedCustomer = cmbCustomer.SelectedItem as CustomerModel ?? walkInCustomer;

                    string paymentMethodCopy = string.IsNullOrWhiteSpace(cmbPaymentMethod.Text)
                        ? PaymentMethods.Cash
                        : cmbPaymentMethod.Text;
                    _salesController.PaymentMethod = paymentMethodCopy;

                    int newSaleId = await _salesController.FinalizeSaleAsync(selectedCustomer.CustomerID);
                    await LoggerUtil.Instance.LogInfoAsync($"SALE SUCCESS! Sale ID: {newSaleId} finalized by user {_currentUser.UserID}. Grand Total: {grandTotal:C2}.");
                    _lastFinalizedSaleId = newSaleId;
                    btnCrystalReport.Text = $"INV-{newSaleId:000000} · Crystal";
                    btnCrystalReport.Enabled = true;
                    CrystalReportLauncher.Open(newSaleId);

                    _salesController.PaymentAmount = 0.00m;
                    cmbCustomer.SelectedIndex = 0;
                    cmbPaymentMethod.SelectedIndex = 0;
                    RefreshCart();
                    await LoadAvailableProducts();
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid Operation (Finalize Sale): {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "CRITICAL: Unexpected error finalizing sale.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnFinalizeSale.Enabled = true; }
        }

        private void btnCrystalReport_Click(object sender, EventArgs e)
        {
            if (!_lastFinalizedSaleId.HasValue)
            {
                MessageBox.Show(
                    "No sale has been processed in this session yet. Process a sale first, or open any sale from Sales History to view its Crystal Report.",
                    "Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CrystalReportLauncher.Open(_lastFinalizedSaleId.Value);
        }

        private async Task<int> GetSelectedCartVariantId()
        {
            if (tblSalesCart.CurrentRow == null)
            {
                throw new InvalidOperationException("No item is currently selected in the cart.");
            }

            if (tblSalesCart.CurrentRow.DataBoundItem is SalesCartModel selectedItem)
            {
                return selectedItem.VariantID;
            }

            if (tblSalesCart.CurrentRow.Cells["VariantID"].Value is int id)
            {
                return id;
            }

            await LoggerUtil.Instance.LogErrorAsync("Structural Error: Could not extract VariantID from the selected cart row.");
            throw new InvalidOperationException("Could not determine the selected item's ID.");
        }

        private async Task<List<int>> GetSelectedCartVariantIds()
        {
            List<int> selectedIDs = new List<int>();

            foreach (DataGridViewRow row in tblSalesCart.SelectedRows)
            {
                if (row.DataBoundItem is SalesCartModel selectedItem)
                {
                    selectedIDs.Add(selectedItem.VariantID);
                }
            }

            if (selectedIDs.Count == 0 && tblSalesCart.CurrentRow != null)
            {
                if (tblSalesCart.CurrentRow.DataBoundItem is SalesCartModel currentItem)
                {
                    selectedIDs.Add(currentItem.VariantID);
                }
            }
            return selectedIDs.Distinct().ToList();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadAvailableProducts();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error refreshing available products.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            string searchFilter = cmbFilter.Text.Trim();

            try
            {
                List<POSProductModel> searchedSaleableProducts = await _salesController.SearchAvailableProductsAsync(searchTerm, searchFilter);
                await LoadAvailableProducts(searchedSaleableProducts);
            }
            catch (InvalidOperationException ioex)
            {
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Error during product search (Query: {searchTerm}, Filter: {searchFilter}).");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void timeTrackerTimer_Tick(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
