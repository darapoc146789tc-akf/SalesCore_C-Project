using SalesManager.Model.Sale;
using SalesManager.Util;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SalesManager.Repository
{
    public class SalesOrderRepository
    {
        private readonly string _connectionString;

        public SalesOrderRepository(string? connectionString = null)
        {
            _connectionString = connectionString ?? ConfigurationUtil.GetConnectionString();
        }

        private static DataTable ConvertOrderItemsToDataTable(List<SalesOrderDraftItemModel> items)
        {
            DataTable dataTable = new DataTable("SalesOrderItemType");
            dataTable.Columns.Add("VariantID", typeof(int));
            dataTable.Columns.Add("Quantity", typeof(int));
            dataTable.Columns.Add("Discount", typeof(decimal));

            foreach (SalesOrderDraftItemModel item in items)
            {
                dataTable.Rows.Add(item.VariantID, item.Quantity, item.Discount);
            }

            return dataTable;
        }

        public async Task<int> CreateOrderAsync(SalesOrderRequestModel request)
        {
            DataTable orderItemsTvP = ConvertOrderItemsToDataTable(request.Items);

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_CreateSalesOrder", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@CustomerID", request.CustomerID);
            sqlCommand.Parameters.AddWithValue("@CreatedByUserID", request.CreatedByUserID);
            sqlCommand.Parameters.AddWithValue("@TaxRate", request.TaxRate);
            sqlCommand.Parameters.AddWithValue("@Notes", (object?)request.Notes ?? DBNull.Value);

            SqlParameter tvpParam = sqlCommand.Parameters.AddWithValue("@OrderItems", orderItemsTvP);
            tvpParam.SqlDbType = SqlDbType.Structured;
            tvpParam.TypeName = "udt_SalesOrderItemType";

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return reader.GetInt32(reader.GetOrdinal("OrderID"));
            }

            throw new InvalidOperationException("Order was not created.");
        }

        public async Task<List<SalesOrderModel>> GetOrdersAsync(int? createdByUserID = null)
        {
            List<SalesOrderModel> orders = new List<SalesOrderModel>();

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSalesOrders", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@CreatedByUserID", (object?)createdByUserID ?? DBNull.Value);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                orders.Add(new SalesOrderModel
                {
                    OrderID = reader.GetInt32(reader.GetOrdinal("OrderID")),
                    OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                    CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                    CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                    Status = reader.GetString(reader.GetOrdinal("Status")),
                    TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                    TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount")),
                    SaleID = reader.IsDBNull(reader.GetOrdinal("SaleID"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("SaleID")),
                    ItemCount = reader.GetInt32(reader.GetOrdinal("ItemCount"))
                });
            }

            return orders;
        }

        public async Task<List<SalesOrderItemModel>> GetOrderItemsAsync(int orderID)
        {
            List<SalesOrderItemModel> items = new List<SalesOrderItemModel>();

            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_GetSalesOrderItems", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@OrderID", orderID);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                items.Add(new SalesOrderItemModel
                {
                    OrderItemID = reader.GetInt32(reader.GetOrdinal("OrderItemID")),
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
                    SubTotal = reader.GetDecimal(reader.GetOrdinal("SubTotal"))
                });
            }

            return items;
        }

        public async Task<(int SaleID, decimal TotalAmount, decimal ChangeDue)> CompleteOrderAsync(
            int orderID, int processedByUserID, decimal paymentAmount, string paymentMethod)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_CompleteSalesOrder", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@OrderID", orderID);
            sqlCommand.Parameters.AddWithValue("@ProcessedByUserID", processedByUserID);
            sqlCommand.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
            sqlCommand.Parameters.AddWithValue("@PaymentMethod", paymentMethod);

            using SqlDataReader reader = await sqlCommand.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return (
                    reader.GetInt32(reader.GetOrdinal("SaleID")),
                    reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                    reader.GetDecimal(reader.GetOrdinal("ChangeDue")));
            }

            throw new InvalidOperationException("Order completion failed.");
        }

        public async Task CancelOrderAsync(int orderID, int processedByUserID)
        {
            using SqlConnection sqlConnection = new SqlConnection(_connectionString);
            await sqlConnection.OpenAsync();

            using SqlCommand sqlCommand = new SqlCommand("sp_CancelSalesOrder", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.AddWithValue("@OrderID", orderID);
            sqlCommand.Parameters.AddWithValue("@ProcessedByUserID", processedByUserID);
            await sqlCommand.ExecuteNonQueryAsync();
        }
    }
}
