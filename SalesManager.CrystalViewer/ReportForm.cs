using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
        // Width of the Product column in the .rpt (3350 twips = 223 px at 96 DPI).
        private const float ProductNameMaxWidthPx = 222f;
        private static readonly Font ProductNameFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly StringFormat ProductNameFormat = StringFormat.GenericTypographic;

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

                // Show how the line total was reached when it is not simply
                // quantity x price (unit prices and per-line discounts).
                if (item.Quantity > 1 || item.Discount > 0)
                {
                    productLines.Add("   @ unit price");
                    quantityLines.Add(string.Empty);
                    priceLines.Add(item.UnitPrice.ToString("N2", CultureInfo.InvariantCulture));
                }

                if (item.Discount > 0)
                {
                    productLines.Add("   item discount");
                    quantityLines.Add(string.Empty);
                    priceLines.Add("-" + item.Discount.ToString("N2", CultureInfo.InvariantCulture));
                }
            }

            // SalesItems.SubTotal is already net of the line discount, so add
            // the discount back to show the receipt-style subtotal.
            decimal grossSubtotal = sale.Subtotal + sale.TotalDiscount;

            productLines.Add(string.Empty);
            quantityLines.Add(string.Empty);
            priceLines.Add(string.Empty);

            productLines.Add("Total items");
            quantityLines.Add(totalQuantity.ToString(CultureInfo.InvariantCulture));
            priceLines.Add(string.Empty);

            productLines.Add("Subtotal");
            quantityLines.Add(string.Empty);
            priceLines.Add(grossSubtotal.ToString("N2", CultureInfo.InvariantCulture));

            productLines.Add("Discount");
            quantityLines.Add(string.Empty);
            priceLines.Add(sale.TotalDiscount > 0
                ? "-" + sale.TotalDiscount.ToString("N2", CultureInfo.InvariantCulture)
                : 0m.ToString("N2", CultureInfo.InvariantCulture));

            productLines.Add("VAT (" + (sale.TaxRate * 100m).ToString("0.##", CultureInfo.InvariantCulture) + "%)");
            quantityLines.Add(string.Empty);
            priceLines.Add(sale.TaxAmount.ToString("N2", CultureInfo.InvariantCulture));

            productLines.Add("TOTAL");
            quantityLines.Add(string.Empty);
            priceLines.Add(sale.TotalAmount.ToString("N2", CultureInfo.InvariantCulture));

            if (sale.RefundedAmount > 0)
            {
                productLines.Add("Refunded (after sale)");
                quantityLines.Add(string.Empty);
                priceLines.Add("-" + sale.RefundedAmount.ToString("N2", CultureInfo.InvariantCulture));
            }

            const string nl = "\r\n";
            Dictionary<string, string> values = new Dictionary<string, string>
            {
                { "pOrderID", sale.InvoiceNumber },
                { "pCustID", sale.Cashier },
                { "pCustName", sale.CustomerName },
                { "pDate", sale.SaleDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                { "pTime", sale.SaleDate.ToString("hh:mm tt", CultureInfo.InvariantCulture) },
                { "pTotalQty", sale.PaymentMethod + " " + sale.PaymentAmount.ToString("N2", CultureInfo.InvariantCulture) },
                { "pTotalAmount", sale.ChangeDue.ToString("N2", CultureInfo.InvariantCulture) },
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

            // The .rpt was originally a generic "bill" layout. Reuse its labels
            // for the details a SalesCore report needs (cashier, payment, change).
            SetReportText(report, "Text7", "Cashier :");
            SetReportText(report, "Text8", "Invoice No. :");
            SetReportText(report, "Text9", "Customer :");
            SetReportText(report, "Text15", "Payment :");
            SetReportText(report, "Text16", "Change :");

            // One extra line of padding: the summed 10pt line heights can be
            // a few twips short, which used to clip the final TOTAL row.
            int detailHeight = LineHeightTwips * (Math.Max(1, productLines.Count) + 1);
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

        private static void SetReportText(ReportDocument report, string objectName, string text)
        {
            foreach (Section section in report.ReportDefinition.Sections)
            {
                foreach (ReportObject reportObject in section.ReportObjects)
                {
                    if (reportObject.Name == objectName && reportObject is TextObject textObject)
                    {
                        textObject.Text = text;
                        return;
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
            // the Product/Qty/Price columns stay aligned. Crystal wraps a long
            // value inside the 3350-twip Product column, which shifts every
            // following row in that column only, so trim by measured width.
            return FitToWidth(name, ProductNameMaxWidthPx);
        }

        private static string FitToWidth(string text, float maxWidth)
        {
            using (Bitmap measureBitmap = new Bitmap(1, 1))
            using (Graphics graphics = Graphics.FromImage(measureBitmap))
            {
                if (MeasureWidth(graphics, text) <= maxWidth)
                    return text;

                const string suffix = "...";
                int low = 0;
                int high = text.Length;
                while (low < high)
                {
                    int mid = (low + high + 1) / 2;
                    string candidate = text.Substring(0, mid).TrimEnd() + suffix;
                    if (MeasureWidth(graphics, candidate) <= maxWidth)
                        low = mid;
                    else
                        high = mid - 1;
                }

                return text.Substring(0, low).TrimEnd() + suffix;
            }
        }

        private static float MeasureWidth(Graphics graphics, string text)
        {
            return graphics.MeasureString(text, ProductNameFont, 10000, ProductNameFormat).Width;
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
