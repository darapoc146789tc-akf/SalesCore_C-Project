using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Model.Product;
using SalesManager.Util;

namespace SalesManager_Debug.UI
{
    public partial class ProductVariantDetailForm : Form
    {
        private delegate Task SaveProductVariantDelegate();

        private readonly ProductController _productController;
        private UserModel _currentUser;

        private int _productID;
        private int _productVariantID;

        private readonly ComboBox cmbUnit = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cmbContent = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtCount = new() { PlaceholderText = "Whole number" };
        private readonly Label preview = new() { BackColor = Color.AliceBlue, ForeColor = Color.MidnightBlue,
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 10, 0) };
        private bool packaged => cmbUnit.SelectedItem is "Pack" or "Box";
        private int? packageCount => packaged && int.TryParse(txtCount.Text, out int n) && n > 0 ? n : null;
        private bool _isEditMode = false;

        public ProductVariantDetailForm(int productID)
        {
            InitializeComponent();
            Text = "Add Product Variant";

            _productID = productID;
            _currentUser = SessionUtil.Instance.CurrentUser;
            _productController = new ProductController();
        }

        public ProductVariantDetailForm(int productID, int productVariantID)
        {
            InitializeComponent();
            Text = "Edit Product Variant";

            _productID = productID;
            _productVariantID = productVariantID;
            _currentUser = SessionUtil.Instance.CurrentUser;
            _isEditMode = true;
            _productController = new ProductController();
        }

        private async void ProductVariantDetailForm_Load(object sender, EventArgs e)
        {
            int D(int value) => LogicalToDeviceUnits(value);
            ClientSize = new Size(D(720), D(550));
            CenterToScreen();
            var unit = new Label { Text = "Selling unit" };
            var content = new Label { Text = "Contains" };
            var count = new Label();
            Controls.AddRange(new Control[] { unit, content, count, cmbUnit, cmbContent, txtCount, preview });
            cmbUnit.Items.AddRange(new[] { "Piece", "Pair", "Set", "Pack", "Box" });
            cmbContent.Items.AddRange(new[] { "Piece", "Pair", "Set" });
            int tab = 0;
            void Field(Label caption, Control input, int x, int y, int width)
            {
                caption.AutoSize = true;
                caption.ForeColor = Color.FromArgb(20, 57, 90);
                caption.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                caption.Location = new Point(D(x), D(y));
                input.Font = new Font("Segoe UI", 12);
                input.SetBounds(D(x), D(y + 25), D(width), D(32));
                input.TabIndex = tab++;
            }
            Field(label1, txtSKU, 20, 14, 330);
            Field(label6, cmbStatus, 370, 14, 330);
            Field(label2, cmbSize, 20, 84, 330);
            Field(label3, cmbColor, 370, 84, 330);
            Field(unit, cmbUnit, 20, 154, 214);
            Field(content, cmbContent, 252, 154, 214);
            Field(count, txtCount, 484, 154, 216);
            Field(label15, txtCostPrice, 20, 224, 330);
            Field(label14, txtSellingPrice, 370, 224, 330);
            Field(label4, txtStockQuantity, 20, 294, 330);
            Field(label5, txtReorderLevel, 370, 294, 330);
            preview.SetBounds(D(20), D(371), D(680), D(100));
            preview.Font = new Font("Segoe UI", 11);
            btnSaveVariant.SetBounds(D(20), D(488), D(200), D(42));
            btnCloseWindow.SetBounds(D(236), D(488), D(170), D(42));
            btnSaveVariant.TabIndex = tab++;
            btnCloseWindow.TabIndex = tab;
            btnCloseWindow.Font = btnSaveVariant.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            void RefreshUnit(object? sender, EventArgs args)
            {
                count.Visible = content.Visible = cmbContent.Visible = txtCount.Visible = packaged;
                if (cmbUnit.SelectedItem is not string selectedUnit)
                {
                    btnSaveVariant.Enabled = false;
                    preview.Text = "Select how you sell this SKU: Piece for one garment, Pair for socks or shoes, Set for an outfit, or Pack / Box for packaged stock.";
                    return;
                }
                string name = selectedUnit.ToLowerInvariant();
                string plural = name == "box" ? "boxes" : name + "s";
                string inside = (cmbContent.SelectedItem as string)?.ToLowerInvariant() ?? "";
                count.Text = inside.Length == 0 ? $"Count per {name}" : $"{cmbContent.SelectedItem}s per {name}";
                label15.Text = $"Cost per {name}";
                label14.Text = $"Selling price per {name}";
                label4.Text = $"Stock ({plural})";
                label5.Text = $"Low-stock threshold ({plural})";
                btnSaveVariant.Enabled = !packaged || (packageCount.HasValue && cmbContent.SelectedIndex >= 0);
                if (!btnSaveVariant.Enabled)
                {
                    preview.Text = inside.Length == 0
                        ? $"Select what one {name} contains and enter the exact count.\nStock and prices refer to whole {plural}."
                        : $"Enter the number of {inside}s in one {name}.\nStock and prices refer to whole {plural}.";
                    return;
                }
                string Amount(long n) => $"{n:N0} {inside}{(n == 1 ? "" : "s")}";
                string example = packaged ? $"1 {name} = {Amount(packageCount!.Value)}"
                    : name == "pair" ? "Pair: two matching items, such as socks or shoes"
                    : name == "set" ? "Set: one complete outfit sold together" : "Piece: one garment, such as a shirt or jeans";
                if (decimal.TryParse(txtSellingPrice.Text, out decimal price))
                    example += $"  •  {price:C2} per {name}";
                if (int.TryParse(txtStockQuantity.Text, out int stock))
                {
                    example += $"\nStock: {stock:N0} {(stock == 1 ? name : plural)}";
                    if (packaged) example += $" = {Amount((long)stock * packageCount!.Value)}";
                }
                preview.Text = example + (!cmbUnit.Enabled ? "\nUnit locked by stock or history. Use a new SKU for a different unit." : "");
            }
            foreach (var dropdown in new[] { cmbUnit, cmbContent })
            {
                dropdown.SelectedIndexChanged += RefreshUnit;
                dropdown.DropDownClosed += RefreshUnit;
            }
            foreach (var input in new[] { txtCount, txtSellingPrice, txtStockQuantity })
                input.TextChanged += RefreshUnit;
            RefreshUnit(null, EventArgs.Empty);
            cmbSize.DataSource = Enum.GetValues(typeof(ProductVariantModel.SizeOption));
            cmbColor.DataSource = Enum.GetValues(typeof(ProductVariantModel.ColorOption));
            cmbStatus.DataSource = Enum.GetValues(typeof(ProductVariantModel.StatusOption));

            if (_isEditMode)
            {
                txtStockQuantity.Enabled = false;
                btnSaveVariant.Enabled = false;
                await LoadProductVariantDetails(_productVariantID);
                if (!IsDisposed) RefreshUnit(null, EventArgs.Empty);
            }
        }

        private async Task LoadProductVariantDetails(int productVariantID)
        {
            try
            {
                ProductVariantModel productVariant = await _productController.GetProductVariantByIDAsync(productVariantID);
                txtSKU.Text = productVariant.SKU;
                cmbUnit.SelectedItem = productVariant.UnitOfMeasure;
                cmbContent.SelectedItem = productVariant.ContentUnit;
                txtCount.Text = productVariant.UnitsPerPackage?.ToString();
                cmbUnit.Enabled = !productVariant.UnitLocked;
                cmbContent.Enabled = txtCount.Enabled = !productVariant.UnitLocked || productVariant.NeedsSetup;
                cmbColor.Text = productVariant.Color;
                cmbStatus.Text = productVariant.Status;
                cmbSize.Text = productVariant.Size;
                txtCostPrice.Text = productVariant.CostPrice.ToString("N");
                txtSellingPrice.Text = productVariant.SellingPrice.ToString("N");
                txtStockQuantity.Text = productVariant.StockQuantity.ToString();
                txtReorderLevel.Text = productVariant.ReorderLevel.ToString();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Failed to load details for Product Variant ID: {productVariantID}.");
                MessageBox.Show("Failed to load product variant details. See logs for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult = DialogResult.Abort;
                Close();
            }
        }

        private void btnCloseWindow_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btnSaveVariant_Click(object sender, EventArgs e)
        {
            try
            {
                SaveProductVariantDelegate saveVariantDelegate;
                saveVariantDelegate = (_isEditMode) ? EditProductVariant : AddProductVariant;
                await saveVariantDelegate();

                string action = _isEditMode ? "updated" : "added";
                MessageBox.Show($"Product variant successfully {action}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (FormatException)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Invalid number format detected on variant save for Product ID {_productID}.");
                MessageBox.Show("Please check that Cost Price, Selling Price, Stock Quantity, and Reorder Level are valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException argEx)
            {
                await LoggerUtil.Instance.LogExceptionAsync(argEx, $"Variant save failed due to validation error for Product ID {_productID}.");
                MessageBox.Show(argEx.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Unexpected error during product variant save for Product ID {_productID}.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task AddProductVariant()
        {
            ProductVariantModel newProductVariant = new ProductVariantModel
            {
                ProductID = _productID,
                SKU = txtSKU.Text.Trim(),
                Size = cmbSize.Text,
                Color = cmbColor.Text,
                UnitOfMeasure = cmbUnit.Text,
                ContentUnit = packaged ? cmbContent.Text : null,
                UnitsPerPackage = packageCount,
                Status = cmbStatus.Text,
                CostPrice = decimal.Parse(txtCostPrice.Text.Trim()),
                SellingPrice = decimal.Parse(txtSellingPrice.Text.Trim()),
                StockQuantity = int.Parse(txtStockQuantity.Text.Trim()),
                ReorderLevel = int.Parse(txtReorderLevel.Text.Trim())
            };

            await _productController.AddProductVariantAsync(newProductVariant, _currentUser.UserID);
            await LoggerUtil.Instance.LogInfoAsync($"Product variant (SKU: {newProductVariant.SKU}) added successfully to Product ID {_productID} by User {_currentUser.UserID}.");
        }

        private async Task EditProductVariant()
        {
            ProductVariantModel editedProductVariant = new ProductVariantModel
            {
                VariantID = _productVariantID,
                ProductID = _productID,
                SKU = txtSKU.Text.Trim(),
                Size = cmbSize.Text,
                Color = cmbColor.Text,
                UnitOfMeasure = cmbUnit.Text,
                ContentUnit = packaged ? cmbContent.Text : null,
                UnitsPerPackage = packageCount,
                CostPrice = decimal.Parse(txtCostPrice.Text.Trim()),
                SellingPrice = decimal.Parse(txtSellingPrice.Text.Trim()),
                Status = cmbStatus.Text,
                ReorderLevel = int.Parse(txtReorderLevel.Text)
            };

            await _productController.EditProductVariantAsync(editedProductVariant);
            await LoggerUtil.Instance.LogInfoAsync($"Product variant ID {_productVariantID} (SKU: {editedProductVariant.SKU}) updated successfully.");
        }
    }
}
