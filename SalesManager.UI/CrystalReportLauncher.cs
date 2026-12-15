using System.Diagnostics;
using SalesManager.Util;

namespace SalesManager.UI
{
    // The .NET Framework viewer runs outside WinForms' owned-window lifecycle.
    internal static class CrystalReportLauncher
    {
        // Only the UI thread starts viewers or ends a session.
        private static readonly List<Process> viewers = new();

        internal static void CloseSessionReports()
        {
            foreach (var viewer in viewers)
            {
                try
                {
                    if (viewer.HasExited) continue;
                    // A report may still be loading or have a modal print dialog open.
                    if (!viewer.CloseMainWindow() || !viewer.WaitForExit(1000))
                    {
                        viewer.Kill();
                        viewer.WaitForExit(1000);
                    }
                }
                catch (InvalidOperationException) when (viewer.HasExited) { }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    _ = LoggerUtil.Instance.LogExceptionAsync(ex, "Could not close a Crystal viewer.");
                }
                finally { viewer.Dispose(); }
            }
            viewers.Clear();
        }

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

                viewers.RemoveAll(viewer =>
                {
                    if (!viewer.HasExited) return false;
                    viewer.Dispose();
                    return true;
                });
                var process = Process.Start(startInfo) ?? throw new InvalidOperationException("Could not open Crystal Reports.");
                viewers.Add(process);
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
