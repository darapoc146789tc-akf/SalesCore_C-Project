using System;
using System.Linq;
using System.Windows.Forms;
using CrystalDecisions.Windows.Forms;

namespace SalesManager.CrystalViewer
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                int Id(string key)
                {
                    string arg = args.FirstOrDefault(a => a.StartsWith(key, StringComparison.Ordinal));
                    return arg == null ? 0 : int.Parse(arg.Substring(key.Length));
                }

                var data = args.Contains("--summary")
                    ? ReportData.ReadSummary()
                    : ReportData.Load(Id("--user-id="), Id("--sale-id="), Id("--return-id="));
                using (var report = data.Render())
                using (var form = new Form { Text = "SalesCore | " + data.Title,
                    StartPosition = FormStartPosition.CenterScreen, Width = 780, Height = 940 })
                {
                    var viewer = new CrystalReportViewer { Dock = DockStyle.Fill,
                        ToolPanelView = ToolPanelViewType.None, ShowRefreshButton = false };
                    form.Controls.Add(viewer);
                    form.Shown += (sender, e) => viewer.ReportSource = report;
                    Application.Run(form);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "SalesCore | Crystal Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
