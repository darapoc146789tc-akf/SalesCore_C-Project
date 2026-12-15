using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace SalesManager.CrystalViewer
{
    internal sealed class ReportData
    {
        // The templates bind the three detail columns to string fields in their embedded schema.
        private readonly DataTable rows = new DataTable("PizzaPoint_BillDetails");
        private readonly string template;
        private readonly string[] header = new string[5];
        private string[] headings = { "Item / unit", "Qty", "PHP" };
        private string[] footer;
        private string caption;
        internal string Title => header[0];

        private ReportData(string name)
        {
            template = name;
            rows.Columns.Add("Billid", typeof(int));
            rows.Columns.Add("OrderID", typeof(int));
            rows.Columns.Add("CustID");
            rows.Columns.Add("CustName");
            rows.Columns.Add("ProductName");
            rows.Columns.Add("ProductQuantity", typeof(double));
            rows.Columns.Add("ProductPrice", typeof(double));
            rows.Columns.Add("Ordertime");
            rows.Columns.Add("OrderDate", typeof(DateTime));
            rows.Columns.Add("Totalqty");
            rows.Columns.Add("TotalAmount");
        }

        private void Add(string name, string qty, string amount)
        {
            int index = rows.Rows.Count + 1;
            rows.Rows.Add(index, index, "", "", name, 0, 0, "", DateTime.Today, qty, amount);
        }

        private static string Money(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);

        internal static ReportData Load(int userId, int saleId, int returnId)
        {
            bool refund = returnId > 0;
            if (userId <= 0 || refund == (saleId > 0))
                throw new ArgumentException("Select a transaction in SalesCore.");
            string connection = Environment.GetEnvironmentVariable("SALESMANAGER_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connection))
                connection = @"Server=(localdb)\MSSQLLocalDB;Database=SalesManager.DB;Trusted_Connection=True;";

            var data = new ReportData(refund ? "RefundReceipt" : "SalesReport");
            using (var db = new SqlConnection(connection))
            using (var command = db.CreateCommand())
            {
                db.Open();
                command.CommandText = @"
                    SELECT S.SaleID, R.ReturnDate, R.RefundAmount, R.RefundMethod, R.Reason, R.IsVoid,
                           RTRIM(P.FirstName + ' ' + P.LastName) AS Processor
                    FROM Sales S
                    JOIN Users U ON U.UserID = @UserID
                    LEFT JOIN SalesReturns R ON R.SaleID = S.SaleID AND R.ReturnID = @ReturnID
                    LEFT JOIN Users P ON P.UserID = R.ProcessedByUserID
                    WHERE ((@ReturnID = 0 AND S.SaleID = @SaleID) OR R.ReturnID = @ReturnID)
                      AND (U.Role IN ('Admin','Manager') OR U.UserID = S.ProcessedByUserID)";
                command.Parameters.AddWithValue("@UserID", userId);
                command.Parameters.AddWithValue("@SaleID", saleId);
                command.Parameters.AddWithValue("@ReturnID", returnId);
                var record = new DataTable();
                using (var reader = command.ExecuteReader()) record.Load(reader);
                if (record.Rows.Count == 0)
                    throw new UnauthorizedAccessException("Transaction unavailable for this user.");
                DataRow reversal = record.Rows[0];
                command.Parameters.Clear();
                command.Parameters.AddWithValue("@SaleID", reversal["SaleID"]);
                command.CommandText = "EXEC dbo.sp_GetSaleDetails @SaleID";
                if (refund)
                {
                    command.Parameters.AddWithValue("@ReturnID", returnId);
                    command.CommandText += "; EXEC dbo.sp_GetSalesReturnItems @ReturnID";
                }
                var results = new DataSet();
                using (var adapter = new SqlDataAdapter(command)) adapter.Fill(results);
                data.Populate(results.Tables[0].Rows[0], results.Tables[refund ? 2 : 1], reversal, returnId);
            }
            return data;
        }

        private void Populate(DataRow sale, DataTable items, DataRow reversal, int returnId)
        {
            bool refund = returnId > 0;
            bool isVoid = (bool)(refund ? reversal : sale)["IsVoid"];
            DateTime date = (DateTime)(refund ? reversal["ReturnDate"] : sale["SaleDate"]);
            header[0] = refund ? $"RET-{returnId:000000}" : (string)sale["InvoiceNumber"];
            header[1] = (string)(refund ? reversal["Processor"] : sale["Cashier"]);
            header[2] = (string)sale["CustomerName"];
            header[3] = refund ? (string)sale["InvoiceNumber"] : date.ToString("yyyy-MM-dd");
            header[4] = date.ToString(refund ? "yyyy-MM-dd hh:mm tt" : "hh:mm tt");
            if (isVoid) caption = refund ? "VOID RECEIPT" : "VOIDED INVOICE";

            decimal net = 0;
            int count = 0;
            foreach (DataRow item in items.Rows)
            {
                decimal line = (decimal)item[refund ? "RefundAmount" : "SubTotal"];
                int qty = (int)item["Quantity"];
                net += line;
                count += qty;
                Add($"{item["ProductName"]} ({item["VariantDetails"]})", qty.ToString(), Money(line));
                Add($"{item["SKU"]} • {Money((decimal)item["UnitPrice"])} / {item["SellingUnit"]}", "", "");
                if (item["UnitsPerPackage"] is int size)
                {
                    long pieces = (long)qty * size;
                    Add($"Contents: {pieces} {item["ContentUnit"].ToString().ToLowerInvariant()}{(pieces == 1 ? "" : "s")}", "", "");
                }
                if (!refund && (decimal)item["Discount"] > 0)
                    Add("   Discount included", "", Money(-(decimal)item["Discount"]));
            }
            decimal total = (decimal)(refund ? reversal["RefundAmount"] : sale["TotalAmount"]);
            Add("Selling units", count.ToString(), "");
            if (refund)
            {
                Add("Refund before VAT", "", Money(net));
                footer = new[] { "Method", (string)reversal["RefundMethod"], isVoid ? "VOID TOTAL" : "REFUND TOTAL", Money(total) };
            }
            else
            {
                decimal discount = (decimal)sale["TotalDiscount"];
                Add("Subtotal", "", Money(net + discount));
                Add("Discount", "", Money(-discount));
                footer = new[] { "Payment", sale["PaymentMethod"] + " " + Money((decimal)sale["PaymentAmount"]),
                    "Change", Money((decimal)sale["ChangeDue"]) };
            }
            Add($"VAT ({(decimal)sale["TaxRate"] * 100:0.##}%)", "", Money(total - net));
            if (refund) Add("Reason: " + reversal["Reason"], "", "");
            else
            {
                Add("TOTAL", "", Money(total));
                decimal refunded = (decimal)sale["RefundedAmount"];
                if (refunded > 0) Add(isVoid ? "Voided" : "Refunded", "", Money(-refunded));
            }
        }

        // The main app streams the already authorized, filtered results; no temporary files.
        internal static ReportData ReadSummary()
        {
            var data = new ReportData("Summary");
            using (var input = new BinaryReader(Console.OpenStandardInput()))
            {
                for (int i = 0; i < 5; i++) data.header[i] = input.ReadString();
                for (int i = 0; i < 3; i++) data.headings[i] = input.ReadString();
                data.footer = new[] { input.ReadString(), input.ReadString(), "Records", input.ReadString() };
                int count = input.ReadInt32();
                for (int i = 0; i < count; i++) data.Add(input.ReadString(), input.ReadString(), input.ReadString());
                if (count == 0) data.Add("No records", "", "");
            }
            return data;
        }

        internal ReportDocument Render()
        {
            var report = new ReportDocument();
            report.Load(Path.Combine(AppContext.BaseDirectory, "Reports", "SalesCore_" + template + ".rpt"));
            report.SetDataSource(rows);
            string[] names = { "pOrderID", "pCustID", "pCustName", "pDate", "pTime", "pTotalQty", "pTotalAmount", "ProductName", "Qty", "Price" };
            string[] values = { header[0], header[1], header[2], header[3], header[4], footer[1], footer[3], "", "", "" };
            foreach (ParameterField field in report.ParameterFields)
            {
                field.CurrentValues.Clear();
                field.CurrentValues.Add(new ParameterDiscreteValue { Value = values[Array.IndexOf(names, field.Name)] });
            }
            void Label(string name, string value) => ((TextObject)report.ReportDefinition.ReportObjects[name]).Text = value;
            if (caption != null) Label("Text18", caption);
            Label("Text14", headings[0]);
            Label("Text19", headings[1]);
            Label("Text20", headings[2]);
            Label("Text15", footer[0]);
            Label("Text16", footer[2]);
            return report;
        }
    }
}
