using SalesManager.Model.Sale;
using SalesManager.Util;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SalesManager.Repository
{
    public class SalesHistoryRepository
    {
        private readonly string _connectionString;

        public SalesHistoryRepository(string? connectionString = null)
        {
            _connectionString = connectionString ?? ConfigurationUtil.GetConnectionString();
        }

        public async Task<List<SalesHistoryItemModel>> GetHistoryAsync(
            DateTime? startDate, DateTime? endDate, string? searchTerm = null, int? processedByUserID = null)
        {
            List<SalesHistoryItemModel> history = new List<SalesHistoryItemModel>();

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSalesHistory", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? DBNull.Value : searchTerm.Trim());
            sqlCommand.Parameters.AddWithValue("@ProcessedByUserID", (object?)processedByUserID ?? DBNull.Value);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                history.Add(new SalesHistoryItemModel
                {
                    SaleID = reader.GetInt32(reader.GetOrdinal("SaleID")),
                    InvoiceNumber = reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                    SaleDate = reader.GetDateTime(reader.GetOrdinal("SaleDate")),
                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                    Cashier = reader.GetString(reader.GetOrdinal("Cashier")),
                    PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                    PaymentAmount = reader.GetDecimal(reader.GetOrdinal("PaymentAmount")),
                    ChangeDue = reader.GetDecimal(reader.GetOrdinal("ChangeDue")),
                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                    TaxRate = reader.GetDecimal(reader.GetOrdinal("TaxRate")),
                    TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount")),
                    ItemCount = reader.GetInt32(reader.GetOrdinal("ItemCount")),
                    RefundedAmount = reader.GetDecimal(reader.GetOrdinal("RefundedAmount")),
                    Status = reader.GetString(reader.GetOrdinal("Status"))
                });
            }

            return history;
        }

        public async Task<SaleDetailsModel?> GetSaleDetailsAsync(int saleID)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSaleDetails", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@SaleID", saleID);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null;
            }

            SaleDetailsModel details = new SaleDetailsModel
            {
                SaleID = reader.GetInt32(reader.GetOrdinal("SaleID")),
                InvoiceNumber = reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                SaleDate = reader.GetDateTime(reader.GetOrdinal("SaleDate")),
                CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                Cashier = reader.GetString(reader.GetOrdinal("Cashier")),
                PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                PaymentAmount = reader.GetDecimal(reader.GetOrdinal("PaymentAmount")),
                ChangeDue = reader.GetDecimal(reader.GetOrdinal("ChangeDue")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                TaxRate = reader.GetDecimal(reader.GetOrdinal("TaxRate")),
                TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount")),
                Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                TotalDiscount = reader.GetDecimal(reader.GetOrdinal("TotalDiscount")),
                RefundedAmount = reader.GetDecimal(reader.GetOrdinal("RefundedAmount"))
            };

            await reader.NextResultAsync();

            while (await reader.ReadAsync())
            {
                details.Items.Add(new SaleDetailItemModel
                {
                    SaleItemID = reader.GetInt32(reader.GetOrdinal("SaleItemID")),
                    VariantID = reader.GetInt32(reader.GetOrdinal("VariantID")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    SKU = reader.GetString(reader.GetOrdinal("SKU")),
                    UnitOfMeasure = reader.GetString(reader.GetOrdinal("UnitOfMeasure")),
                    ContentUnit = reader["ContentUnit"] as string,
                    UnitsPerPackage = reader["UnitsPerPackage"] as int?,
                    VariantDetails = reader.GetString(reader.GetOrdinal("VariantDetails")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
                    Discount = reader.GetDecimal(reader.GetOrdinal("Discount")),
                    SubTotal = reader.GetDecimal(reader.GetOrdinal("SubTotal")),
                    RefundedQuantity = reader.GetInt32(reader.GetOrdinal("RefundedQuantity")),
                    RefundedNet = (decimal)reader["RefundedNet"],
                    ReturnableQuantity = reader.GetInt32(reader.GetOrdinal("ReturnableQuantity"))
                });
            }

            return details;
        }

        public async Task<List<SalesReturnModel>> GetReturnsAsync(
            DateTime? startDate, DateTime? endDate, string? searchTerm = null, int? processedByUserID = null)
        {
            List<SalesReturnModel> returns = new List<SalesReturnModel>();

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSalesReturns", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@StartDate", (object?)startDate ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@EndDate", (object?)endDate ?? DBNull.Value);
            sqlCommand.Parameters.AddWithValue("@SearchTerm", string.IsNullOrWhiteSpace(searchTerm) ? DBNull.Value : searchTerm.Trim());
            sqlCommand.Parameters.AddWithValue("@ProcessedByUserID", (object?)processedByUserID ?? DBNull.Value);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                returns.Add(new SalesReturnModel
                {
                    ReturnID = reader.GetInt32(reader.GetOrdinal("ReturnID")),
                    ReturnNumber = reader.GetString(reader.GetOrdinal("ReturnNumber")),
                    ReturnDate = reader.GetDateTime(reader.GetOrdinal("ReturnDate")),
                    SaleID = reader.GetInt32(reader.GetOrdinal("SaleID")),
                    InvoiceNumber = reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                    ProcessedBy = reader.GetString(reader.GetOrdinal("ProcessedBy")),
                    RefundAmount = reader.GetDecimal(reader.GetOrdinal("RefundAmount")),
                    RefundMethod = reader.GetString(reader.GetOrdinal("RefundMethod")),
                    Reason = reader.GetString(reader.GetOrdinal("Reason")),
                    ItemCount = reader.GetInt32(reader.GetOrdinal("ItemCount"))
                });
            }

            return returns;
        }

        public async Task<List<SalesReturnItemModel>> GetReturnItemsAsync(int returnID)
        {
            List<SalesReturnItemModel> items = new List<SalesReturnItemModel>();

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSalesReturnItems", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@ReturnID", returnID);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new SalesReturnItemModel
                {
                    ReturnItemID = reader.GetInt32(reader.GetOrdinal("ReturnItemID")),
                    SaleItemID = reader.GetInt32(reader.GetOrdinal("SaleItemID")),
                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                    SKU = reader.GetString(reader.GetOrdinal("SKU")),
                    UnitOfMeasure = reader.GetString(reader.GetOrdinal("UnitOfMeasure")),
                    ContentUnit = reader["ContentUnit"] as string,
                    UnitsPerPackage = reader["UnitsPerPackage"] as int?,
                    VariantDetails = reader.GetString(reader.GetOrdinal("VariantDetails")),
                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                    UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
                    RefundAmount = reader.GetDecimal(reader.GetOrdinal("RefundAmount"))
                });
            }

            return items;
        }

        // Who processed a sale, so the controller can keep cashiers on their own sales.
        // Returns null when the sale does not exist.
        public async Task<int?> GetSaleProcessedByUserIDAsync(int saleID)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand(
                "SELECT ProcessedByUserID FROM Sales WHERE SaleID = @SaleID", sqlConnection);
            sqlCommand.Parameters.AddWithValue("@SaleID", saleID);

            object? result = await sqlCommand.ExecuteScalarAsync();
            return result == null || result == DBNull.Value ? null : Convert.ToInt32(result);
        }

        // Who processed the original sale behind a return. Null when the return does not exist.
        public async Task<int?> GetReturnProcessedByUserIDAsync(int returnID)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand(
                @"SELECT S.ProcessedByUserID FROM SalesReturns R
                  INNER JOIN Sales S ON S.SaleID = R.SaleID
                  WHERE R.ReturnID = @ReturnID", sqlConnection);
            sqlCommand.Parameters.AddWithValue("@ReturnID", returnID);

            object? result = await sqlCommand.ExecuteScalarAsync();
            return result == null || result == DBNull.Value ? null : Convert.ToInt32(result);
        }

        public async Task<SalesReturnResultModel> ProcessReturnAsync(SalesReturnRequestModel request)
        {
            DataTable returnItems = new DataTable("SaleReturnItemType");
            returnItems.Columns.Add("SaleItemID", typeof(int));
            returnItems.Columns.Add("Quantity", typeof(int));

            foreach (SalesReturnRequestItemModel item in request.Items)
            {
                returnItems.Rows.Add(item.SaleItemID, item.Quantity);
            }

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_ProcessSaleReturn", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@SaleID", request.SaleID);
            sqlCommand.Parameters.AddWithValue("@ProcessedByUserID", request.ProcessedByUserID);
            sqlCommand.Parameters.AddWithValue("@RefundMethod", request.RefundMethod);
            sqlCommand.Parameters.AddWithValue("@IsVoid", request.IsVoid);
            sqlCommand.Parameters.AddWithValue("@Reason", request.Reason);

            SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@ReturnItems", returnItems);
            tvpParam.SqlDbType = SqlDbType.Structured;
            tvpParam.TypeName = "udt_SaleReturnItemType";

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new SalesReturnResultModel
                {
                    ReturnID = reader.GetInt32(reader.GetOrdinal("ReturnID")),
                    RefundAmount = reader.GetDecimal(reader.GetOrdinal("RefundAmount"))
                };
            }

            throw new InvalidOperationException("Return processing failed.");
        }
    }
}
