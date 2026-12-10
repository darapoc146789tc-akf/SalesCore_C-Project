using SalesManager.Model.Sale;
using System.Drawing.Printing;

namespace SalesManager.UI
{
    public partial class SalesInvoiceForm : Form
    {
        private readonly SaleDetailsModel _details;

        // Index of the next invoice line to print; reset at the start of every print job
        // so long invoices continue on a second page instead of being clipped.
        private int _printItemIndex;

        public SalesInvoiceForm(SaleDetailsModel details)
        {
            InitializeComponent();

            printDocument.BeginPrint += printDocument_BeginPrint;

            _details = details;

            lblInvoiceNumber.Text = details.InvoiceNumber;
            lblInvoiceDate.Text = details.SaleDate.ToString("MMMM dd, yyyy hh:mm tt");
            lblCashier.Text = details.Cashier;
            lblCustomer.Text = details.CustomerName;
            lblPaymentMethod.Text = details.PaymentMethod;
            lblSubtotal.Text = details.Subtotal.ToString("C2");
            lblDiscount.Text = details.TotalDiscount.ToString("C2");
            lblTax.Text = $"{details.TaxAmount:C2} ({details.TaxRate * 100:0.##}%)";
            lblTotal.Text = details.TotalAmount.ToString("C2");
            lblPaid.Text = details.PaymentAmount.ToString("C2");
            lblChange.Text = details.ChangeDue.ToString("C2");
            lblRefunded.Text = details.RefundedAmount.ToString("C2");
        }

        private void SalesInvoiceForm_Load(object sender, EventArgs e)
        {
            dgvItems.DataSource = _details.Items;

            if (dgvItems.Columns["SaleItemID"] != null) dgvItems.Columns["SaleItemID"].Visible = false;
            if (dgvItems.Columns["VariantID"] != null) dgvItems.Columns["VariantID"].Visible = false;
            if (dgvItems.Columns["RefundedQuantity"] != null) dgvItems.Columns["RefundedQuantity"].Visible = false;
            if (dgvItems.Columns["ReturnableQuantity"] != null) dgvItems.Columns["ReturnableQuantity"].Visible = false;
            if (dgvItems.Columns["ProductName"] != null) dgvItems.Columns["ProductName"].HeaderText = "Product";
            if (dgvItems.Columns["VariantDetails"] != null) dgvItems.Columns["VariantDetails"].HeaderText = "Variant";
            if (dgvItems.Columns["UnitPrice"] != null) dgvItems.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
            if (dgvItems.Columns["Discount"] != null) dgvItems.Columns["Discount"].DefaultCellStyle.Format = "C2";
            if (dgvItems.Columns["SubTotal"] != null)
            {
                dgvItems.Columns["SubTotal"].HeaderText = "Line Total";
                dgvItems.Columns["SubTotal"].DefaultCellStyle.Format = "C2";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printPreviewDialog.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void printDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            _printItemIndex = 0;
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics? graphics = e.Graphics;
            if (graphics == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g = graphics;
            float left = e.MarginBounds.Left;
            float right = e.MarginBounds.Right;
            float bottom = e.MarginBounds.Bottom;

            using Font titleFont = new Font("Segoe UI", 22, FontStyle.Bold);
            using Font headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
            using Font normalFont = new Font("Segoe UI", 9);
            using Font smallFont = new Font("Segoe UI", 8);

            bool isFirstPage = _printItemIndex == 0;
            float y = DrawPageHeader(g, titleFont, headerFont, normalFont, smallFont, left, right, e.MarginBounds.Top, isFirstPage);

            // Space the totals block (separator + up to 7 rows + footer) needs on the last page.
            const float lineHeight = 17f;
            int totalRows = _details.RefundedAmount > 0 ? 7 : 6;
            float totalsReserve = 8 + 6 + totalRows * (normalFont.GetHeight(g) + 2) + 26;

            int pageStartIndex = _printItemIndex;
            while (_printItemIndex < _details.Items.Count)
            {
                bool isLastItem = _printItemIndex == _details.Items.Count - 1;
                float needed = lineHeight + (isLastItem ? totalsReserve : 0f);

                // Never return an empty page: always draw at least one line.
                if (y + needed > bottom && _printItemIndex > pageStartIndex)
                {
                    break;
                }

                SaleDetailItemModel item = _details.Items[_printItemIndex];
                string name = $"{item.ProductName} ({item.VariantDetails}) [{item.SKU}]";
                if (name.Length > 62)
                {
                    name = name.Substring(0, 59) + "...";
                }

                g.DrawString(name, normalFont, Brushes.Black, left, y);
                g.DrawString(item.Quantity.ToString(), normalFont, Brushes.Black, left + 365, y);
                g.DrawString(item.UnitPrice.ToString("F2"), normalFont, Brushes.Black, left + 410, y);
                g.DrawString(item.Discount.ToString("F2"), normalFont, Brushes.Black, left + 485, y);
                g.DrawString(item.SubTotal.ToString("F2"), normalFont, Brushes.Black, left + 555, y);
                y += lineHeight;
                _printItemIndex++;
            }

            e.HasMorePages = _printItemIndex < _details.Items.Count;
            if (e.HasMorePages)
            {
                return;
            }

            y += 8;
            g.DrawLine(Pens.Black, left + 360, y, right, y);
            y += 8;
            DrawTotalRow(g, normalFont, "Subtotal", _details.Subtotal, left + 360, right, ref y);
            DrawTotalRow(g, normalFont, "Discount", _details.TotalDiscount, left + 360, right, ref y);
            DrawTotalRow(g, normalFont, $"VAT ({_details.TaxRate * 100:0.##}%)", _details.TaxAmount, left + 360, right, ref y);
            DrawTotalRow(g, headerFont, "TOTAL", _details.TotalAmount, left + 360, right, ref y);
            DrawTotalRow(g, normalFont, "Amount Paid", _details.PaymentAmount, left + 360, right, ref y);
            DrawTotalRow(g, normalFont, "Change", _details.ChangeDue, left + 360, right, ref y);

            if (_details.RefundedAmount > 0)
            {
                DrawTotalRow(g, normalFont, "Refunded", _details.RefundedAmount, left + 360, right, ref y);
            }

            y += 26;
            g.DrawString("This serves as your official sales invoice.", smallFont, Brushes.Black, left, y);
        }

        // Returns the Y position just below the column headings for this page.
        private float DrawPageHeader(Graphics g, Font titleFont, Font headerFont, Font normalFont, Font smallFont,
            float left, float right, float top, bool isFirstPage)
        {
            float y = top;

            if (isFirstPage)
            {
                g.DrawString("SalesCore", titleFont, Brushes.Black, left, y);
                y += 42;
                g.DrawString("WPWJ+55Q, Paz St, Balayan, 4213 Batangas", smallFont, Brushes.Black, left, y);
                y += 16;
                g.DrawString("Tel: (420) 921-7261   Email: support@salescore.com", smallFont, Brushes.Black, left, y);
                y += 22;

                g.DrawString("SALES INVOICE", headerFont, Brushes.Black, left, y);
                g.DrawString($"Invoice No: {_details.InvoiceNumber}", normalFont, Brushes.Black, left + 360, y);
                y += 20;
                g.DrawString($"Date: {_details.SaleDate:MMMM dd, yyyy hh:mm tt}", normalFont, Brushes.Black, left, y);
                g.DrawString($"Payment: {_details.PaymentMethod}", normalFont, Brushes.Black, left + 360, y);
                y += 18;
                g.DrawString($"Customer: {_details.CustomerName}", normalFont, Brushes.Black, left, y);
                g.DrawString($"Cashier: {_details.Cashier}", normalFont, Brushes.Black, left + 360, y);
                y += 24;
            }
            else
            {
                g.DrawString("SALES INVOICE (continued)", headerFont, Brushes.Black, left, y);
                g.DrawString($"Invoice No: {_details.InvoiceNumber}", normalFont, Brushes.Black, left + 360, y);
                y += 24;
            }

            g.DrawLine(Pens.Black, left, y, right, y);
            y += 6;
            g.DrawString("ITEM", headerFont, Brushes.Black, left, y);
            g.DrawString("QTY", headerFont, Brushes.Black, left + 360, y);
            g.DrawString("PRICE", headerFont, Brushes.Black, left + 410, y);
            g.DrawString("DISC", headerFont, Brushes.Black, left + 485, y);
            g.DrawString("TOTAL", headerFont, Brushes.Black, left + 555, y);
            y += 18;

            return y;
        }

        private static void DrawTotalRow(Graphics g, Font font, string label, decimal value, float left, float right, ref float y)
        {
            g.DrawString(label, font, Brushes.Black, left, y);
            string text = value.ToString("C2");
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black, right - size.Width, y);
            y += font.GetHeight(g) + 2;
        }
    }
}
