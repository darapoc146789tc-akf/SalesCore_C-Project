using System;
using System.Windows.Forms;

namespace SalesManager.CrystalViewer
{
    // Tiny .NET Framework sidecar that shows one sale as an SAP Crystal Report.
    //
    // The main SalesCore app (.NET 8) cannot host Crystal Reports itself: SAP's
    // Crystal Reports for Visual Studio targets .NET Framework only. The main
    // app therefore launches this exe when the user asks for the Crystal
    // version of a sale's report from Sales History.
    //
    // Arguments (all optional except --sale-id):
    //   --sale-id=<int>    sale to report on
    //   --user-id=<int>    logged-in user in the main app (ownership check)
    //   --role=<string>    Admin or Cashier (Admin may view any sale)
    // The connection string comes from the SALESMANAGER_CONNECTION_STRING
    // environment variable, falling back to the team's LocalDB default.
    internal static class Program
    {
        private const string DefaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=SalesManager.DB;Trusted_Connection=True;";

        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            int saleId = 0;
            int userId = 0;
            string role = "Admin";

            foreach (string arg in args)
            {
                if (arg.StartsWith("--sale-id=", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(arg.Substring("--sale-id=".Length), out saleId);
                else if (arg.StartsWith("--user-id=", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(arg.Substring("--user-id=".Length), out userId);
                else if (arg.StartsWith("--role=", StringComparison.OrdinalIgnoreCase))
                    role = arg.Substring("--role=".Length);
            }

            if (saleId <= 0)
            {
                MessageBox.Show(
                    "No sale was selected. Open a sale from Sales History in SalesCore and choose Crystal Report.",
                    "SalesCore Sales Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string connectionString =
                Environment.GetEnvironmentVariable("SALESMANAGER_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
                connectionString = DefaultConnectionString;

            Application.Run(new ReportForm(saleId, userId, role, connectionString));
        }
    }
}
