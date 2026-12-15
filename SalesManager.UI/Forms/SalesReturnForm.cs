using SalesManager.Controller;
using SalesManager.Model.Sale;
using SalesManager.Util;

namespace SalesManager.UI
{
    public partial class SalesReturnForm : Form
    {
        private readonly SalesHistoryController _salesHistoryController;
        private readonly int _saleID;

        private SaleDetailsModel? _details;

        private readonly bool _isVoid;

        public SalesReturnForm(int saleID, bool isVoid = false)
        {
            InitializeComponent();

            _salesHistoryController = new SalesHistoryController();
            _saleID = saleID;

            _isVoid = isVoid;
            // Keep the confirmation and amount together even on a laptop display.
            btnProcessReturn.Location = new Point(txtReason.Left, lblRefundAmount.Top);
            btnClose.Location = new Point(txtReason.Right - btnClose.Width, btnProcessReturn.Top);
            ClientSize = new Size(ClientSize.Width, btnProcessReturn.Bottom + 18);
            BuildGridColumns();
            dgvReturnItems.Columns["VariantDetails"].HeaderText = "Variant / selling unit";
            dgvReturnItems.Columns["VariantDetails"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvReturnItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvReturnItems.Columns["ReturnQuantity"].DefaultCellStyle.BackColor = Color.AliceBlue;
            if (isVoid)
            {
                Text = lblTitle.Text = "Void entire sale";
                btnProcessReturn.Text = "Confirm Void";
                txtReason.PlaceholderText = "Reason for voiding this invoice";
                cmbRefundMethod.Enabled = false;
                dgvReturnItems.ReadOnly = true;
            }
            cmbRefundMethod.SelectedIndex = 0;
            txtReason.MaxLength = 200;
        }

        private void BuildGridColumns()
        {
            dgvReturnItems.Columns.Clear();
            dgvReturnItems.AutoGenerateColumns = false;

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "Product",
                ReadOnly = true,
                FillWeight = 150
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SKU",
                HeaderText = "SKU",
                ReadOnly = true,
                FillWeight = 80
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "VariantDetails",
                HeaderText = "Variant",
                ReadOnly = true,
                FillWeight = 90
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoldQuantity",
                HeaderText = "Sold",
                ReadOnly = true,
                FillWeight = 50
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RefundedQuantity",
                HeaderText = "Refunded",
                ReadOnly = true,
                FillWeight = 65
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ReturnQuantity",
                HeaderText = "Return Qty",
                ReadOnly = false,
                FillWeight = 70
            });
            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RefundLine",
                HeaderText = "Refund",
                ReadOnly = true,
                FillWeight = 80
            });
        }

        private async void SalesReturnForm_Load(object sender, EventArgs e)
        {
            try
            {
                _details = await _salesHistoryController.GetSaleDetailsAsync(_saleID);
                if (_details == null)
                {
                    MessageBox.Show("The sale could not be found.", "Sales Return", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                cmbRefundMethod.SelectedItem = _details.PaymentMethod;
                lblInvoice.Text = _details.InvoiceNumber;
                lblCustomer.Text = _details.CustomerName;
                lblSaleDate.Text = _details.SaleDate.ToString("g");
                lblOriginalTotal.Text = _details.TotalAmount.ToString("C2");
                lblRefunded.Text = _details.RefundedAmount.ToString("C2");

                dgvReturnItems.Rows.Clear();
                foreach (SaleDetailItemModel item in _details.Items)
                {
                    int index = dgvReturnItems.Rows.Add(
                        item.ProductName,
                        item.SKU,
                        $"{item.VariantDetails} / {item.SellingUnit}",
                        item.Quantity,
                        item.RefundedQuantity,
                        _isVoid ? item.Quantity : 0,
                        CalculateLineRefund(item, _isVoid ? item.Quantity : 0).ToString("C2"));

                    dgvReturnItems.Rows[index].Tag = item;

                    if (item.ReturnableQuantity == 0)
                    {
                        dgvReturnItems.Rows[index].DefaultCellStyle.BackColor = Color.Gainsboro;
                        dgvReturnItems.Rows[index].Cells["ReturnQuantity"].ReadOnly = true;
                    }
                }

                RefreshRefundPreview();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error loading sales return form.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void dgvReturnItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvReturnItems.Columns[e.ColumnIndex].Name != "ReturnQuantity")
            {
                return;
            }

            DataGridViewRow row = dgvReturnItems.Rows[e.RowIndex];
            if (row.Tag is not SaleDetailItemModel item)
            {
                return;
            }

            string value = row.Cells["ReturnQuantity"].Value?.ToString() ?? "0";
            if (!int.TryParse(value, out int quantity) || quantity < 0)
            {
                quantity = 0;
            }

            quantity = Math.Min(quantity, item.ReturnableQuantity);
            row.Cells["ReturnQuantity"].Value = quantity;

            decimal lineRefund = CalculateLineRefund(item, quantity);
            row.Cells["RefundLine"].Value = lineRefund.ToString("C2");

            RefreshRefundPreview();
        }

        private void RefreshRefundPreview()
        {
            if (_details == null)
            {
                return;
            }

            decimal netRefund = 0m;

            foreach (DataGridViewRow row in dgvReturnItems.Rows)
            {
                if (row.Tag is not SaleDetailItemModel item)
                {
                    continue;
                }

                int quantity = ParseQuantity(row.Cells["ReturnQuantity"].Value);
                netRefund += Math.Round(item.SubTotal * quantity / item.Quantity, 2, MidpointRounding.AwayFromZero);
            }

            decimal tax = Math.Round(netRefund * _details.TaxRate, 2, MidpointRounding.AwayFromZero);
            lblRefundAmount.Text = (netRefund + tax).ToString("C2");
        }

        private decimal CalculateLineRefund(SaleDetailItemModel item, int quantity)
        {
            if (_details == null || item.Quantity <= 0 || quantity <= 0)
            {
                return 0m;
            }

            decimal net = Math.Round(item.SubTotal * quantity / item.Quantity, 2, MidpointRounding.AwayFromZero);
            decimal tax = Math.Round(net * _details.TaxRate, 2, MidpointRounding.AwayFromZero);
            return net + tax;
        }

        private static int ParseQuantity(object? value)
        {
            return int.TryParse(value?.ToString(), out int quantity) && quantity > 0 ? quantity : 0;
        }

        private async void btnProcessReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_details == null)
                {
                    throw new InvalidOperationException("The sale has not loaded yet.");
                }

                List<SalesReturnRequestItemModel> items = new List<SalesReturnRequestItemModel>();

                foreach (DataGridViewRow row in dgvReturnItems.Rows)
                {
                    if (row.Tag is not SaleDetailItemModel item)
                    {
                        continue;
                    }

                    int quantity = ParseQuantity(row.Cells["ReturnQuantity"].Value);
                    if (quantity > 0)
                    {
                        items.Add(new SalesReturnRequestItemModel
                        {
                            SaleItemID = item.SaleItemID,
                            Quantity = quantity
                        });
                    }
                }

                if (items.Count == 0)
                {
                    throw new InvalidOperationException("Please enter a return quantity for at least one item.");
                }

                if (_isVoid && MessageBox.Show($"Void {_details.InvoiceNumber}, reverse {_details.TotalAmount:C2} and restore all stock?",
                    "Confirm Void", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    return;

                btnProcessReturn.Enabled = false;
                SalesReturnResultModel result = await _salesHistoryController.ProcessReturnAsync(
                    _saleID, cmbRefundMethod.Text, txtReason.Text, items, _isVoid);

                await LoggerUtil.Instance.LogInfoAsync(
                    $"Return {result.ReturnID} processed for sale {_saleID}. Refund: {result.RefundAmount:C2}.");

                MessageBox.Show($"RET-{result.ReturnID:000000} saved. Amount: {result.RefundAmount:C2}",
                    _isVoid ? "Sale voided" : "Refund recorded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CrystalReportLauncher.OpenRefund(result.ReturnID);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Sales return rejected: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Sales Return", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Error processing sales return.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnProcessReturn.Enabled = true; }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
