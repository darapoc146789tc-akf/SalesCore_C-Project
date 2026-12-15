using SalesManager.Controller;
using SalesManager.Model;
using SalesManager.Model.Enums;
using SalesManager.Model.Inventory;
using SalesManager.Model.Sale;
using SalesManager.Util;
using System.Text;

namespace SalesManager.UI
{
    public partial class ReportsManagementControls : UserControl
    {
        private readonly SalesController _saleController;
        private readonly InventoryController _inventoryController;
        private readonly UserController _userController;

        private List<UserModel> _cashiers;

        private object? _currentReportList;
        private object? _currentKPIModel;

        private UserModel _currentUser;
        private ReportType _reportType;


        private struct ReportTimeFrame
        {
            public string Period { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
        }

        public ReportsManagementControls()
        {
            InitializeComponent();

            _saleController = new SalesController();
            _inventoryController = new InventoryController();
            _userController = new UserController();
            _cashiers = new List<UserModel>();
            _currentUser = SessionUtil.Instance.CurrentUser;
            _reportType = ReportType.SalesSummary;

            InitializeControls();
            dgvReport.AllowUserToAddRows = false;
        }

        private void InitializeControls()
        {
            cmbProcessedBy.Enabled = _currentUser.Role.Equals("Admin");
            cmbReportType.Enabled = _currentUser.Role.Equals("Admin");

            cmbReportType.SelectedIndex = 0;
            cmbReportPeriod.SelectedIndex = 0;

            cmbProcessedBy.Items.Add
            (
                _currentUser.Role.Equals("Admin")
                ?   "All Cashier"
                :   _currentUser.FullName
            );
            cmbProcessedBy.SelectedIndex = 0;

        }

        private void SetupReportsUI()
        {
            dgvReport.DataSource = null;

            lblReportHeader.Text = $"Daily {_reportType.GetDescription()} Report";

            lblLeftKPI.Text = 0.ToString("C2");
            lblMiddleKPI.Text = "0";
            lblRightKPI.Text = 0.ToString("C2");
            lblLeftSubKPI.Text = "0 transactions";

            switch (_reportType)
            {
                case ReportType.SalesSummary:
                    dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    lblLeftKPIHeader.Text = "Total Sales";
                    lblMiddleKPIHeader.Text = "Items Sold";
                    lblRightKPIHeader.Text = "Average Sale";
                    cmbReportPeriod.Enabled = true;
                    break;
                case ReportType.InventoryStock:
                    dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    lblLeftKPIHeader.Text = "Low Stock Items";
                    lblMiddleKPIHeader.Text = "SKUs In Stock";
                    lblRightKPIHeader.Text = "Total Inventory Value";
                    cmbReportPeriod.Enabled = false;
                    break;
                case ReportType.InventoryMovement:
                    dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    lblLeftKPIHeader.Text = "Total Units Sold";
                    lblMiddleKPIHeader.Text = "Total Adjustments";
                    lblRightKPIHeader.Text = "Net Inventory Change";
                    cmbReportPeriod.Enabled = true;
                    break;
            }
        }

        private void cmbReportPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCustom = cmbReportPeriod.Text.Equals(ReportPeriod.Custom.GetDescription());
            dtpFromDate.Enabled = isCustom;
            dtpToDate.Enabled = isCustom;
        }

        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            cmbReportPeriod.SelectedIndex = 0;
            cmbProcessedBy.SelectedIndex = 0;
            cmbReportType.SelectedIndex = 0;
            dtpFromDate.Value = DateTime.Today;
            dtpToDate.Value = DateTime.Today;
        }

        private ReportTimeFrame GetReportTimeFrame()
        {
            if (cmbReportPeriod.SelectedItem == null)
            {
                throw new InvalidOperationException("Please select a valid report time period.");
            }

            string periodDescription = cmbReportPeriod.Text.Trim();
            DateTime? customStart = null;
            DateTime? customEnd = null;

            if (periodDescription.Equals(ReportPeriod.Custom.GetDescription()))
            {
                customStart = dtpFromDate.Value.Date;
                customEnd = dtpToDate.Value.Date.AddDays(1).AddTicks(-1);

                if (customStart > customEnd)
                {
                    throw new InvalidOperationException("Invalid date range. The 'From' date cannot be after the 'To' date.");
                }
            }

            ReportPeriod selectedPeriod = Enum.GetValues(typeof(ReportPeriod))
                .Cast<ReportPeriod>().
                FirstOrDefault(p => p.GetDescription().Equals(periodDescription, StringComparison.OrdinalIgnoreCase));

            string periodName = selectedPeriod.ToString();

            if (string.IsNullOrEmpty(periodName))
            {
                periodName = periodDescription;
            }

            return new ReportTimeFrame
            {
                Period = periodName,
                StartDate = customStart,
                EndDate = customEnd
            };
        }

        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            btnGenerate.Enabled = false;
            SetupReportsUI();

            try
            {
                await DisplayReportData();
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogWarningAsync($"Report generation blocked: {ioex.Message}");
                MessageBox.Show(ioex.Message, "Invalid Operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, $"Critical error during report generation for {_reportType}.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerate.Enabled = true;
            }
        }

        private async Task DisplayReportData()
        {
            ReportTimeFrame timeFrame = GetReportTimeFrame();
            string headerText = $"{_reportType.GetDescription()} Report";

            if (_reportType == ReportType.InventoryMovement || _reportType == ReportType.SalesSummary)
            {
                if (timeFrame.StartDate.HasValue && timeFrame.EndDate.HasValue)
                {
                    string startDate = timeFrame.StartDate.Value.ToString("MMM dd, yyyy");
                    string endDate = timeFrame.EndDate.Value.ToString("MMM dd, yyyy");
                    headerText = $"{_reportType.GetDescription()} Report from {startDate} to {endDate}";
                }
                else
                {
                    headerText = $"{timeFrame.Period} {_reportType.GetDescription()} Report";
                }
            }
            lblReportHeader.Text = headerText;

            switch (_reportType)
            {
                case ReportType.SalesSummary:
                    int? cashierIdFilter = null;

                    if (_currentUser.Role.Equals("Cashier"))
                    {
                        cashierIdFilter = _currentUser.UserID;
                    }
                    else if (!cmbProcessedBy.Text.Equals("All Cashier"))
                    {
                        cashierIdFilter = _cashiers.FirstOrDefault(c => c.FullName.Equals(cmbProcessedBy.Text))?.UserID;
                    }

                    if (cashierIdFilter == null)
                    {
                        _currentKPIModel = await _saleController.GetKPIsAsync(timeFrame.Period, timeFrame.StartDate, timeFrame.EndDate);
                    }
                    else
                    {
                        _currentKPIModel = await _saleController.GetKPIsAsync(timeFrame.Period, timeFrame.StartDate, timeFrame.EndDate, cashierIdFilter);
                    }

                    _currentReportList = await _saleController.GetSalesReportAsync(
                        timeFrame.Period,
                        timeFrame.StartDate,
                        timeFrame.EndDate,
                        cashierIdFilter
                    );
                    break;

                case ReportType.InventoryStock:
                    _currentKPIModel = await _inventoryController.GetStockKPIsAsync();
                    _currentReportList = await _inventoryController.GetStockReportAsync();
                    break;

                case ReportType.InventoryMovement:
                    _currentKPIModel = await _inventoryController.GetMovementKPIsAsync(timeFrame.Period, timeFrame.StartDate, timeFrame.EndDate);
                    _currentReportList = await _inventoryController.GenerateMovementReportAsync(timeFrame.Period, timeFrame.StartDate, timeFrame.EndDate);
                    break;

                default:
                    throw new InvalidOperationException($"Report type '{_reportType}' is not implemented.");
            }

            UpdateKPIDisplay();
            UpdateDataGridView();
        }

        private void UpdateKPIDisplay()
        {
            if (_currentKPIModel == null) return;

            if (_currentKPIModel is SalesReportKPIModel salesKPI)
            {
                lblLeftKPI.Text = salesKPI.TotalSalesRevenue.ToString("C2");
                lblRightKPI.Text = salesKPI.AverageSaleValue.ToString("C2");
                lblLeftSubKPI.Text = PluralUtil.Count(salesKPI.TransactionCount, "transaction", "transactions");
                lblMiddleKPI.Text = salesKPI.ItemsSoldCount.ToString("N0");
            }
            else if (_currentKPIModel is InventoryStockKPIModel stockKPI)
            {
                lblLeftKPI.Text = stockKPI.TotalSKUsBelowReorderLevel.ToString("N0");
                lblLeftSubKPI.Text = $"Low Stock Rate of {(stockKPI.LowStockRate / 100m):P2}";
                lblMiddleKPI.Text = stockKPI.TotalSKUsInStock.ToString("N0");
                lblRightKPI.Text = stockKPI.TotalInventoryValue.ToString("C2");
            }
            else if (_currentKPIModel is InventoryMovementKPIModel movementKPI)
            {
                lblLeftKPI.Text = movementKPI.TotalUnitsSold.ToString("N0");
                lblLeftSubKPI.Text = $"{movementKPI.TotalUnitsReceived.ToString("N0")} units received";
                lblMiddleKPI.Text = movementKPI.TotalAdjustments.ToString("N0");
                lblRightKPI.Text = movementKPI.NetInventoryChange.ToString("N0");
            }
        }

        private void UpdateDataGridView()
        {
            dgvReport.DataSource = _currentReportList;

            if (_currentReportList is List<SalesReportItemModel>)
            {
                dgvReport.Columns["SaleID"].HeaderText = "Sale ID";
                dgvReport.Columns["SaleDate"].HeaderText = "Date";
                dgvReport.Columns["ProcessedBy"].HeaderText = "Cashier";
                dgvReport.Columns["ProductName"].HeaderText = "Product Name";
                dgvReport.Columns["VariantDetails"].HeaderText = "Variant Details";
                dgvReport.Columns["TotalAmount"].HeaderText = "Total Amount";
                dgvReport.Columns["UnitPrice"].HeaderText = "Unit Price";
                dgvReport.Columns["GrossProfit"].HeaderText = "Gross Profit";

                dgvReport.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                dgvReport.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                dgvReport.Columns["Discount"].DefaultCellStyle.Format = "C2";
                dgvReport.Columns["Revenue"].DefaultCellStyle.Format = "C2";
                dgvReport.Columns["COGS"].DefaultCellStyle.Format = "C2";
                dgvReport.Columns["GrossProfit"].DefaultCellStyle.Format = "C2";
            }
            else if (_currentReportList is List<InventoryStockReportModel>)
            {
                dgvReport.Columns["ProductName"].HeaderText = "Product Name";
                dgvReport.Columns["CategoryName"].HeaderText = "Category";
                dgvReport.Columns["VariantDetails"].HeaderText = "Variant Details";
                dgvReport.Columns["StockQuantity"].HeaderText = "Stock Quantity";
                dgvReport.Columns["ReorderLevel"].HeaderText = "Reorder Level";
            }
            else
            {
                dgvReport.Columns["ChangeDate"].HeaderText = "Date";
                dgvReport.Columns["QuantityChange"].HeaderText = "Quantity Change";
                dgvReport.Columns["ProcessedBy"].HeaderText = "Processor";
                dgvReport.Columns["TransactionReferenceID"].HeaderText = "Transaction ID";
                dgvReport.Columns["ProductName"].HeaderText = "Product Name";
                dgvReport.Columns["VariantDetails"].HeaderText = "Variant Details";
            }
        }

        private async Task LoadCashierNames()
        {
            if (!_currentUser.Role.Equals("Admin"))
            {
                return;
            }

            _cashiers = await _userController.GetAllCashierAsync();
            foreach (UserModel cashier in _cashiers)
            {
                cmbProcessedBy.Items.Add(cashier.FullName);
            }
        }

        private async void ReportsManagementControls_Load(object sender, EventArgs e)
        {
            try
            {
                SetupReportsUI();
                await LoadCashierNames();
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Critical error during initial report data load on startup.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedDescription = cmbReportType.Text.Trim();

            ReportType newReportType = Enum.GetValues(typeof(ReportType))
                .Cast<ReportType>()
                .FirstOrDefault(r => r.GetDescription().Equals(selectedDescription, StringComparison.OrdinalIgnoreCase));

            _reportType = newReportType;
            cmbProcessedBy.Enabled = _reportType.Equals(ReportType.SalesSummary) && _currentUser.Role.Equals("Admin");

            switch (newReportType)
            {
                case ReportType.SalesSummary:
                    if (cmbProcessedBy.Items.Count > 0)
                    {
                        cmbProcessedBy.Items.Remove("N/A");
                        cmbProcessedBy.SelectedIndex = 0;
                    }

                    if (cmbReportPeriod.Items.Count > 0)
                    {
                        cmbReportPeriod.Items.Remove("Snapshot");
                        cmbReportPeriod.SelectedIndex = 0;
                    }
                    cmbReportPeriod.Enabled = true;
                    break;
                case ReportType.InventoryStock:
                    cmbProcessedBy.Items.Add("N/A");
                    cmbReportPeriod.Items.Add("Snapshot");

                    cmbProcessedBy.SelectedIndex = cmbProcessedBy.Items.IndexOf("N/A");
                    cmbReportPeriod.SelectedIndex = cmbReportPeriod.Items.IndexOf("Snapshot");
                    cmbReportPeriod.Enabled = false;
                    break;
                case ReportType.InventoryMovement:
                    if (cmbReportPeriod.Items.Contains("Snapshot"))
                    {
                        cmbReportPeriod.Items.Remove("Snapshot");
                        cmbReportPeriod.SelectedIndex = 0;
                        cmbReportPeriod.Enabled = true;
                    }

                    cmbProcessedBy.Items.Add("N/A");
                    cmbProcessedBy.SelectedIndex = cmbProcessedBy.Items.IndexOf("N/A");
                    break;
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("Generate a report first.", "Crystal Reports");
                return;
            }

            CrystalReportLauncher.OpenSummary(writer =>
            {
                writer.Write(lblReportHeader.Text);
                writer.Write(_currentUser.FullName);
                writer.Write(DateTime.Now.ToString("g"));
                writer.Write($"{lblLeftKPIHeader.Text}: {lblLeftKPI.Text} • {lblLeftSubKPI.Text}");
                writer.Write($"{lblMiddleKPIHeader.Text}: {lblMiddleKPI.Text}");
                writer.Write("Product / details");
                writer.Write(_currentReportList is List<InventoryStockReportModel> ? "Stock" : "Qty");
                writer.Write(_currentReportList switch
                {
                    List<SalesReportItemModel> => "Revenue",
                    List<InventoryStockReportModel> => "Reorder",
                    _ => "Ref."
                });
                writer.Write(lblRightKPIHeader.Text);
                writer.Write(lblRightKPI.Text);
                writer.Write(dgvReport.Rows.Count.ToString());
                writer.Write(dgvReport.Rows.Count);
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    switch (row.DataBoundItem)
                    {
                        case SalesReportItemModel sale:
                            writer.Write($"{sale.SaleDate:d} • {sale.ProductName} ({sale.VariantDetails}) / {sale.UnitOfMeasure} • Profit {sale.GrossProfit:C2}");
                            writer.Write(sale.Quantity.ToString());
                            writer.Write(sale.Revenue.ToString("C2"));
                            break;
                        case InventoryStockReportModel stock:
                            writer.Write($"{stock.SKU} • {stock.ProductName} ({stock.VariantDetails}) / {stock.UnitOfMeasure} • {stock.Status}");
                            writer.Write(stock.StockQuantity.ToString());
                            writer.Write(stock.ReorderLevel.ToString());
                            break;
                        case InventoryMovementReportModel movement:
                            writer.Write($"{movement.ChangeDate:d} • {movement.SKU} • {movement.ProductName} / {movement.UnitOfMeasure} • {movement.Reason}");
                            writer.Write(movement.QuantityChange.ToString());
                            writer.Write(movement.TransactionReferenceID?.ToString() ?? "-");
                            break;
                    }
                }
            });
        }

        private async void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.DataSource == null)
                {
                    throw new InvalidOperationException("Please generate a report first before attempting to export.");
                }

                using (SaveFileDialog saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "CSV files (*.csv)|*.csv";
                    saveDialog.Title = "Save DataGrid as CSV File";
                    saveDialog.FileName = "Export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        btnExportExcel.Enabled = false;
                        await ExportToCsvAsync(saveDialog.FileName);
                        MessageBox.Show($"Report successfully exported to:\n{saveDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (InvalidOperationException ioex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ioex, ioex.Message);
                MessageBox.Show(ioex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                await LoggerUtil.Instance.LogExceptionAsync(ex, "Critical error during the process of exporting to a CSV.");
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnExportExcel.Enabled = true;
            }
        }

        private async Task ExportToCsvAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new InvalidOperationException("Invalid file path.");
            }

            StringBuilder csvBuilder = new StringBuilder();

            StringBuilder headerRow = new StringBuilder();
            for (int i = 0; i < dgvReport.Columns.Count; i++)
            {
                if (dgvReport.Columns[i].Visible)
                {
                    headerRow.Append(FormatCsvData(dgvReport.Columns[i].HeaderText));
                    if (i < dgvReport.Columns.Count - 1)
                    {
                        headerRow.Append(",");
                    }
                }
            }
            csvBuilder.AppendLine(headerRow.ToString());

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (!row.IsNewRow)
                {
                    var dataRow = new StringBuilder();
                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                    {
                        if (dgvReport.Columns[i].Visible)
                        {
                            object cellValue = row.Cells[i].Value;
                            string? cellString = cellValue != null ? cellValue.ToString() : string.Empty;

                            dataRow.Append(FormatCsvData(cellString));
                            if (i < dgvReport.Columns.Count - 1)
                            {
                                dataRow.Append(",");
                            }
                        }
                    }
                    csvBuilder.AppendLine(dataRow.ToString());
                }
            }
            await File.WriteAllTextAsync(filePath, csvBuilder.ToString(), Encoding.UTF8);
        }

        private static string FormatCsvData(string? data)
        {
            data ??= string.Empty;

            if (data.Contains(",") || data.Contains("\"") || data.Contains("\n"))
            {
                data = data.Replace("\"", "\"\"");
                return $"\"{data}\"";
            }
            return data;
        }

        private void dgvReport_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_currentReportList is List<InventoryStockReportModel>)
            {
                DataGridViewRow row = dgvReport.Rows[e.RowIndex];

                int stockQuantity = 0;
                int reorderLevel = 0;

                if (row.Cells["StockQuantity"] != null && row.Cells["StockQuantity"].Value != null)
                {
                    int.TryParse(row.Cells["StockQuantity"].Value.ToString(), out stockQuantity);
                }

                if (row.Cells["ReorderLevel"] != null && row.Cells["ReorderLevel"].Value != null)
                {
                    int.TryParse(row.Cells["ReorderLevel"].Value.ToString(), out reorderLevel);
                }


                if (stockQuantity == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else if (stockQuantity <= reorderLevel)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192);
                    row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = dgvReport.DefaultCellStyle.BackColor;
                    row.DefaultCellStyle.ForeColor = dgvReport.DefaultCellStyle.ForeColor;
                }
            }
        }
    }
}
