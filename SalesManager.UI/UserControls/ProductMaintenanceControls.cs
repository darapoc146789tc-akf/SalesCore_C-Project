using SalesManager.Controller;
using SalesManager.Model.Product;
using SalesManager.Util;
using SalesManager_Debug.UI;

namespace SalesManager.UI
{
    public partial class ProductMaintenanceControls : UserControl
    {
        private readonly ProductController _productController;
        private ProductModel? _selectedProduct;

        public ProductMaintenanceControls()
        {
            InitializeComponent();
            _productController = new ProductController();
            cmbFilter.SelectedIndex = 0;
        }

        private async void ProductMaintenanceScreen_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadProducts();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Critical error during Product Maintenance Screen initialization (LoadProducts).");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProducts(List<ProductModel>? searchedProducts = null)
        {
            List<ProductModel> products = searchedProducts ?? await _productController.GetProductsAsync();

            if (IsDisposed) return;
            tblProductMaster.DataSource = products;
            if (products.Any())
            {
                tblProductMaster.Columns["ProductID"].HeaderText = "Product ID";
                tblProductMaster.Columns["ProductName"].HeaderText = "Product Name";
            }
            else if (searchedProducts != null)
            {
                await LoggerUtil.Instance.LogInfoAsync("Product search completed, no products found matching criteria.");
                MessageBox.Show("No products found matching your search criteria.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async Task LoadProductVariants(int productId)
        {
            List<ProductVariantModel> productVariants = await _productController.GetProductVariantsAsync(productId);
            if (IsDisposed || _selectedProduct?.ProductID != productId) return;
            label4.Text = productVariants.Count == 0
                ? $"No variants for {_selectedProduct.ProductName} · Choose Add Variant to create one"
                : $"Product variants ({productVariants.Count}) · {_selectedProduct.ProductName}";
            btnEditVariant.Enabled = btnDeleteVariant.Enabled = productVariants.Count > 0;
            _selectedProduct.SellingUnits = productVariants.Count == 0 ? "No variants"
                : string.Join(", ", productVariants.Select(v => v.SellingUnit).Distinct().OrderBy(u => u));
            tblProductMaster.Invalidate();
            if (productVariants.Any(v => v.NeedsSetup))
                label4.Text = $"{_selectedProduct.ProductName} · Edit Variant to specify package contents";
            tblProductVariants.DataSource = productVariants;
            tblProductVariants.Columns["VariantID"].HeaderText = "Variant ID";
            tblProductVariants.Columns["ProductID"].HeaderText = "Product ID";
            tblProductVariants.Columns["CostPrice"].HeaderText = "Cost Price";
            tblProductVariants.Columns["SellingPrice"].HeaderText = "Unit Price";
            tblProductVariants.Columns["StockQuantity"].HeaderText = "Stock Quantity";
            tblProductVariants.Columns["ReorderLevel"].HeaderText = "Reorder Level";
            tblProductVariants.Columns["CostPrice"].DefaultCellStyle.Format = "C2";
            tblProductVariants.Columns["SellingPrice"].DefaultCellStyle.Format = "C2";
        }

        private async void tblProductMaster_CurrentCellChanged(object? sender, EventArgs e)
        {
            if (Disposing || IsDisposed) return;
            var product = tblProductMaster.CurrentRow?.DataBoundItem as ProductModel;
            if (ReferenceEquals(_selectedProduct, product)) return;
            _selectedProduct = product;
            tblProductVariants.DataSource = null;
            btnEditVariant.Enabled = btnDeleteVariant.Enabled = false;
            btnAddVariant.Enabled = product != null;
            label4.Text = product == null ? "Product variants · Select a product" : $"Loading variants for {product.ProductName}…";
            if (product == null) return;

            try
            {
                await LoadProductVariants(product.ProductID);
            }
            catch (Exception ex)
            {
                if (IsDisposed || product != _selectedProduct) return;
                label4.Text = "Could not load variants · Click Refresh to retry";
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Error loading variants for product {product.ProductID}.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {
                using (ProductDetailForm productDetailsForm = new ProductDetailForm())
                {
                    if (productDetailsForm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadProducts();
                    }
                }
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error adding new product.");
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnAddVariant_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblProductMaster.CurrentRow == null)
                {
                    await LoggerUtil.Instance.LogWarningAsync("User attempted to add variant without selecting a product.");
                    throw new InvalidOperationException("Please select a product first to add a variant.");
                }

                int selectedProductID = tblProductMaster.CurrentRow.Cells["ProductID"].Value is int id ? id : -1;
                using (ProductVariantDetailForm productVariantDetailsForm = new ProductVariantDetailForm(selectedProductID))
                {
                    if (productVariantDetailsForm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadProductVariants(selectedProductID);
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
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error adding new product variant.");
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnEditProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblProductMaster.CurrentRow == null)
                {
                    await LoggerUtil.Instance.LogWarningAsync("User attempted to edit product without selecting a product.");
                    throw new InvalidOperationException("Please select a product to edit.");
                }

                int selectedProductID = tblProductMaster.CurrentRow.Cells["ProductID"].Value is int id ? id : -1;
                using (ProductDetailForm productDetailsForm = new ProductDetailForm(selectedProductID))
                {
                    if (productDetailsForm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadProducts();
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
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error editing product.");
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblProductMaster.CurrentRow == null)
                {
                    await LoggerUtil.Instance.LogWarningAsync("User attempted to delete product without selecting a product.");
                    throw new InvalidOperationException("Please select a product to delete.");
                }

                DialogResult confirmDeleteResult = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmDeleteResult == DialogResult.Yes)
                {
                    int selectedProductID = tblProductMaster.CurrentRow.Cells["ProductID"].Value is int id ? id : -1;
                    await _productController.DeleteProductAsync(selectedProductID);
                    MessageBox.Show("Product deleted successfully", "Delete Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync(ioex.Message);
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error deleting product.");
                MessageBox.Show($"Error deleting product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                await LoadProducts();
            }
        }

        private async void btnEditVariant_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblProductMaster.CurrentRow == null || tblProductVariants.CurrentRow == null)
                {
                    await LoggerUtil.Instance.LogWarningAsync("User attempted to edit variant without selecting a product or variant.");
                    throw new InvalidOperationException("Please select both a product and a variant to edit.");
                }

                int selectedProductVariantID = tblProductVariants.CurrentRow.Cells["VariantID"].Value is int id ? id : -1;
                int selectedProductID = tblProductMaster.CurrentRow.Cells["ProductID"].Value is int pid ? pid : -1;

                using (ProductVariantDetailForm productVariantDetailsForm = new ProductVariantDetailForm(selectedProductID, selectedProductVariantID))
                {
                    if (productVariantDetailsForm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadProductVariants(selectedProductID);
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
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error editing product variant.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDeleteVariant_Click(object sender, EventArgs e)
        {
            try
            {
                if (tblProductMaster.CurrentRow == null || tblProductVariants.CurrentRow == null)
                {
                    await LoggerUtil.Instance.LogWarningAsync("User attempted to delete variant without selecting a product or variant.");
                    throw new InvalidOperationException("Please select both a product and a variant to delete.");
                }

                DialogResult confirmDeleteResult = MessageBox.Show(
                    "Are you sure you want to delete this product variant?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmDeleteResult == DialogResult.Yes)
                {
                    int selectedProductVariantID = tblProductVariants.CurrentRow.Cells["VariantID"].Value is int id ? id : -1;
                    int selectedProductID = tblProductMaster.CurrentRow.Cells["ProductID"].Value is int pid ? pid : -1;

                    await _productController.DeleteProductVariantAsync(selectedProductVariantID);
                    await LoadProductVariants(selectedProductID);

                    await LoggerUtil.Instance.LogWarningAsync($"Product Variant ID {selectedProductVariantID} deleted successfully.");
                    MessageBox.Show("Product variant deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync(ioex.Message);
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error deleting product variant.");
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string searchFilter = cmbFilter.Text;
            string searchTerm = txtSearch.Text;

            try
            {
                List<ProductModel> searchedProducts = await _productController.SearchProductsAsync(searchTerm, searchFilter);
                await LoadProducts(searchedProducts);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Error during product search (Query: {searchTerm}, Filter: {searchFilter}).");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtSearch.Focus();
            cmbFilter.SelectedIndex = 0;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                await LoadProducts();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error refreshing all products.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
