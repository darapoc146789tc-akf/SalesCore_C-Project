using System.Diagnostics;
using SalesManager.Util;

namespace SalesManager.UI
{
    // SAP Crystal Reports only runs on .NET Framework, so the Crystal version
    // of a sale's report opens in a small companion viewer
    // (SalesManager.CrystalViewer) placed next to this app. This helper is
    // shared by Sales History and the Point of Sale screen.
    internal static class CrystalReportLauncher
    {
        internal static void Open(int saleId) => Launch($"--sale-id={saleId}");
        internal static void OpenRefund(int returnId) => Launch($"--return-id={returnId}");
        internal static void OpenSummary(Action<BinaryWriter> write) => Launch("--summary", write);

        private static void Launch(string argument, Action<BinaryWriter>? write = null)
        {
            try
            {
                var user = SessionUtil.Instance.RequireLogin();

                string viewerPath = Path.Combine(AppContext.BaseDirectory, "SalesManager.CrystalViewer.exe");
                if (!File.Exists(viewerPath))
                {
                    MessageBox.Show(
                        "The Crystal Reports viewer (SalesManager.CrystalViewer.exe) is not installed next to SalesCore. " +
                        "Build the SalesManager.CrystalViewer project, copy its output beside SalesCore, and install " +
                        "the SAP Crystal Reports runtime (64-bit) on this PC.",
                        "Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProcessStartInfo startInfo = new ProcessStartInfo(viewerPath)
                {
                    // Must be false so the connection-string environment
                    // variable below is actually passed to the viewer.
                    UseShellExecute = false,
                    WorkingDirectory = AppContext.BaseDirectory,
                    RedirectStandardInput = write != null
                };
                startInfo.ArgumentList.Add(argument);
                startInfo.ArgumentList.Add($"--user-id={user.UserID}");
                startInfo.Environment[ConfigurationUtil.CONNECTION_STRING_ENVIRONMENT_VARIABLE] =
                    ConfigurationUtil.GetConnectionString();

                using var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Could not open Crystal Reports.");
                if (write != null)
                {
                    using var writer = new BinaryWriter(process.StandardInput.BaseStream);
                    write(writer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Crystal Report", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
