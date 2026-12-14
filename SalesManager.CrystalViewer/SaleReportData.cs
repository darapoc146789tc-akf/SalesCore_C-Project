using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace SalesManager.CrystalViewer
{
    // Loads everything the Crystal report needs for one sale, using the same
    // stored procedure the main app's SalesHistory screen relies on
    // (sp_GetSaleDetails: header row, then item rows).
    internal static class SaleReportData
    {
        internal sealed class Item
        {
            internal string ProductName = string.Empty;
            internal string VariantDetails = string.Empty;
            internal int Quantity;
            internal decimal UnitPrice;
            internal decimal Discount;
            internal decimal SubTotal;
        }

        internal sealed class Sale
        {
            internal string InvoiceNumber = string.Empty;
            internal DateTime SaleDate;
            internal int CustomerID;
            internal string CustomerName = string.Empty;
            internal string Cashier = string.Empty;
            internal string PaymentMethod = string.Empty;
            internal decimal PaymentAmount;
            internal decimal ChangeDue;
            internal decimal TotalAmount;
            internal decimal TaxRate;
            internal decimal TaxAmount;
            internal decimal Subtotal;
            internal decimal TotalDiscount;
            internal decimal RefundedAmount;
            internal readonly List<Item> Items = new List<Item>();
        }

        // Returns null when the sale does not exist. Mirrors the ownership rule
        // of the main app: cashiers may only work with sales they processed.
        internal static Sale Load(string connectionString, int saleId, int userId, string role)
        {
            EnsureOwnership(connectionString, saleId, userId, role);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("sp_GetSaleDetails", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", saleId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        Sale sale = new Sale
                        {
                            InvoiceNumber = GetString(reader, "InvoiceNumber"),
                            SaleDate = reader.GetDateTime(reader.GetOrdinal("SaleDate")),
                            CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            CustomerName = GetString(reader, "CustomerName"),
                            Cashier = GetString(reader, "Cashier"),
                            PaymentMethod = GetString(reader, "PaymentMethod"),
                            PaymentAmount = reader.GetDecimal(reader.GetOrdinal("PaymentAmount")),
                            ChangeDue = reader.GetDecimal(reader.GetOrdinal("ChangeDue")),
                            TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                            TaxRate = reader.GetDecimal(reader.GetOrdinal("TaxRate")),
                            TaxAmount = reader.GetDecimal(reader.GetOrdinal("TaxAmount")),
                            Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                            TotalDiscount = reader.GetDecimal(reader.GetOrdinal("TotalDiscount")),
                            RefundedAmount = reader.GetDecimal(reader.GetOrdinal("RefundedAmount"))
                        };

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                sale.Items.Add(new Item
                                {
                                    ProductName = GetString(reader, "ProductName"),
                                    VariantDetails = GetString(reader, "VariantDetails"),
                                    Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                                    UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
                                    Discount = reader.GetDecimal(reader.GetOrdinal("Discount")),
                                    SubTotal = reader.GetDecimal(reader.GetOrdinal("SubTotal"))
                                });
                            }
                        }

                        return sale;
                    }
                }
            }
        }

        private static void EnsureOwnership(string connectionString, int saleId, int userId, string role)
        {
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                return;

            int? ownerId;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(
                    "SELECT ProcessedByUserID FROM Sales WHERE SaleID = @SaleID", connection))
                {
                    command.Parameters.AddWithValue("@SaleID", saleId);
                    object result = command.ExecuteScalar();
                    ownerId = result == null || result == DBNull.Value ? (int?)null : Convert.ToInt32(result);
                }
            }

            if (ownerId == null)
                throw new InvalidOperationException("The selected sale could not be found.");
            if (ownerId.Value != userId)
                throw new UnauthorizedAccessException("You can only view your own sales.");
        }

        private static string GetString(SqlDataReader reader, string column)
        {
            int ordinal = reader.GetOrdinal(column);
            return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
        }
    }
}
