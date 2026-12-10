using SalesManager.Util;
using Microsoft.Data.SqlClient;

namespace SalesManager.Controller.Tests
{
    /// <summary>
    /// Marks a read-only integration test that needs the published SalesManager.DB database.
    /// The test is skipped, not failed, when the database cannot be reached.
    /// </summary>
    public sealed class LocalDbFactAttribute : FactAttribute
    {
        public LocalDbFactAttribute()
        {
            try
            {
                using SqlConnection connection = new SqlConnection(ConfigurationUtil.GetConnectionString() + ";Connect Timeout=3");
                connection.Open();
            }
            catch (Exception ex)
            {
                Skip = $"SalesManager.DB is not reachable: {ex.Message}";
            }
        }
    }
}
