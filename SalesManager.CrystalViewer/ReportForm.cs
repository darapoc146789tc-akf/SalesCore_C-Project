using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Windows.Forms;

namespace SalesManager.CrystalViewer
{
    // Shows one sale with the SalesCore Crystal report (Reports\SalesCore_SalesReport.rpt).
    //
    // The .rpt was designed as a classic bill: its header values and line items
    // are string parameters rather than database fields. We therefore feed the
    // report one newline-joined value per line-item column and grow the three
    // detail objects so every line fits. The (empty) database table only
    // satisfies the report's original table definition.
    internal sealed class ReportForm : Form
    {
        // Height of one 10pt Arial line inside the detail objects, in twips.
        private const int LineHeightTwips = 221;
        private const int MaxProductNameLength = 38;

        private readonly int _saleId;
        private readonly int _userId;
        private readonly string _role;
        private readonly string _connectionString;

        private readonly CrystalReportViewer _viewer;
        private ReportDocument _report;
        private bool _reportShown;

        internal ReportForm(int saleId, int userId, string role, string connectionString)
        {
            _saleId = saleId;
            _userId = userId;
            _role = role;
            _connectionString = connectionString;

            Text = "SalesCore Sales Report";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new System.Drawing.Size(760, 980);
            MinimumSize = new System.Drawing.Size(520, 640);

            _viewer = new CrystalReportViewer();
            _viewer.Dock = DockStyle.Fill;
            _viewer.ToolPanelView = ToolPanelViewType.None;
            Controls.Add(_viewer);
        }

        // Assign the report only once the form (and viewer) are shown: handing
        // ReportSource to the viewer earlier makes it start fetching before
        // the data and parameter values are in place.
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_reportShown)
                return;
            _reportShown = true;

            try
            {
                ShowReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "SalesCore Sales Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_report != null)
            {
                _report.Dispose();
                _report = null;
            }
            base.OnFormClosed(e);
        }

        private void ShowReport()
        {
            SaleReportData.Sale sale = SaleReportData.Load(_connectionString, _saleId, _userId, _role);
            if (sale == null)
                throw new InvalidOperationException("The selected sale could not be found.");

            _report = new ReportDocument();
            _report.Load(ResolveReportPath());
            _report.SetDataSource(BuildEmptyBillDetails());
            ApplyValues(_report, sale);

            // Deliberately no RefreshReport() here: assigning ReportSource makes
            // the viewer fetch and render on its own, while RefreshReport()
            // re-fetches in a way that fails with "The parameter is incorrect"
            // for this parameterized report.
            _viewer.ReportSource = _report;

            Text = "SalesCore Sales Report (" + sale.InvoiceNumber + ")";
        }

        private static string ResolveReportPath()
        {
            string besideExe = Path.Combine(
                AppContext.BaseDirectory, "Reports", "SalesCore_SalesReport.rpt");
            if (File.Exists(besideExe))
                return besideExe;

            string inSourceTree = Path.Combine(
                AppContext.BaseDirectory, "..", "..", "..", "Reports", "SalesCore_SalesReport.rpt");
            if (File.Exists(inSourceTree))
                return Path.GetFullPath(inSourceTree);

            throw new FileNotFoundException(
                "The SalesCore Crystal report file (SalesCore_SalesReport.rpt) was not found next to this program.");
        }

        private static void ApplyValues(ReportDocument report, SaleReportData.Sale sale)
        {
            List<string> productLines = new List<string>();
            List<string> quantityLines = new List<string>();
            List<string> priceLines = new List<string>();
            int totalQuantity = 0;

            foreach (SaleReportData.Item item in sale.Items)
            {
                productLines.Add(FormatProductName(item));
                quantityLines.Add(item.Quantity.ToString(CultureInfo.InvariantCulture));
                priceLines.Add(item.SubTotal.ToString("N2", CultureInfo.InvariantCulture));
                totalQuantity += item.Quantity;
            }

            const string nl = "\r\n";
            Dictionary<string, string> values = new Dictionary<string, string>
            {
                { "pOrderID", sale.InvoiceNumber },
                { "pCustID", sale.CustomerID.ToString(CultureInfo.InvariantCulture) },
                { "pCustName", sale.CustomerName },
                { "pDate", sale.SaleDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                { "pTime", sale.SaleDate.ToString("hh:mm tt", CultureInfo.InvariantCulture) },
                { "pTotalQty", totalQuantity.ToString(CultureInfo.InvariantCulture) },
                { "pTotalAmount", sale.Subtotal.ToString("N2", CultureInfo.InvariantCulture) },
                { "ProductName", string.Join(nl, productLines.ToArray()) },
                { "Qty", string.Join(nl, quantityLines.ToArray()) },
                { "Price", string.Join(nl, priceLines.ToArray()) }
            };

            foreach (ParameterField field in report.ParameterFields)
            {
                string value;
                if (values.TryGetValue(field.Name, out value))
                {
                    field.CurrentValues.Clear();
                    field.CurrentValues.Add(new ParameterDiscreteValue { Value = value });
                }
            }

            int detailHeight = LineHeightTwips * Math.Max(1, sale.Items.Count);
            foreach (Section section in report.ReportDefinition.Sections)
            {
                foreach (ReportObject reportObject in section.ReportObjects)
                {
                    if (reportObject.Name == "ProductName1"
                        || reportObject.Name == "Qty1"
                        || reportObject.Name == "Price1")
                    {
                        reportObject.Height = detailHeight;
                    }
                }
            }
        }

        private static string FormatProductName(SaleReportData.Item item)
        {
            string name = item.ProductName;
            if (!string.IsNullOrWhiteSpace(item.VariantDetails))
                name = name + " (" + item.VariantDetails.Trim() + ")";

            // The report page is narrow receipt stock; keep names on one line so
            // the Product/Qty/Price columns stay aligned.
            if (name.Length > MaxProductNameLength)
                name = name.Substring(0, MaxProductNameLength - 3) + "...";
            return name;
        }

        // The .rpt still describes the sample bill table it was built from; the
        // report is parameter-driven, so an empty table with matching columns
        // is all the engine needs.
        private static DataTable BuildEmptyBillDetails()
        {
            DataTable table = new DataTable("PizzaPoint_BillDetails");
            table.Columns.Add("Billid", typeof(int));
            table.Columns.Add("OrderID", typeof(int));
            table.Columns.Add("CustID", typeof(int));
            table.Columns.Add("CustName", typeof(string));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("ProductQuantity", typeof(string));
            table.Columns.Add("ProductPrice", typeof(string));
            table.Columns.Add("Ordertime", typeof(TimeSpan));
            table.Columns.Add("OrderDate", typeof(DateTime));
            table.Columns.Add("Totalqty", typeof(string));
            table.Columns.Add("TotalAmount", typeof(string));
            return table;
        }
    }
}
