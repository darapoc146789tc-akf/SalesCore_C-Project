using SalesManager.Model;
using SalesManager.Util;
using Microsoft.Data.SqlClient;

namespace SalesManager.Repository
{
    public class CustomerRepository
    {
        private readonly string _connectionString;

        private const string CustomerColumns =
            "CustomerID, FirstName, LastName, Phone, Email, LoyaltyPoints";

        private const string WalkInPredicate =
            "NOT (FirstName = 'Walk-In' AND LastName = 'Customer')";

        public CustomerRepository(string? connectionString = null)
        {
            _connectionString = connectionString ?? ConfigurationUtil.GetConnectionString();
        }

        public async Task<CustomerModel?> GetWalkInCustomerAsync()
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                // The seed script identifies the walk-in customer by name, so do the same instead of assuming ID 1.
                string query = $"SELECT TOP 1 {CustomerColumns} FROM Customers WHERE FirstName = 'Walk-In' AND LastName = 'Customer' ORDER BY CustomerID";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader sqlDataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        if (await sqlDataReader.ReadAsync())
                        {
                            return MapCustomer(sqlDataReader);
                        }
                    }
                }
            }
            return null;
        }

        public async Task<CustomerModel?> GetByIdAsync(int customerId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string query = $"SELECT {CustomerColumns} FROM Customers WHERE CustomerID = @CustomerID";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CustomerID", customerId);

                    using (SqlDataReader sqlDataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        if (await sqlDataReader.ReadAsync())
                        {
                            return MapCustomer(sqlDataReader);
                        }
                    }
                }
            }

            return null;
        }

        public async Task<List<CustomerModel>> GetAllAsync(bool includeWalkIn = false)
        {
            List<CustomerModel> customers = new List<CustomerModel>();

            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string walkInFilter = includeWalkIn ? string.Empty : $" WHERE {WalkInPredicate}";
                string query = $"SELECT {CustomerColumns} FROM Customers{walkInFilter} ORDER BY LastName, FirstName, CustomerID";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                using (SqlDataReader sqlDataReader = await sqlCommand.ExecuteReaderAsync())
                {
                    while (await sqlDataReader.ReadAsync())
                    {
                        customers.Add(MapCustomer(sqlDataReader));
                    }
                }
            }

            return customers;
        }

        public async Task<List<CustomerModel>> SearchAsync(string searchTerm, string searchFilter)
        {
            List<CustomerModel> customers = new List<CustomerModel>();

            // The column comes from a fixed list in CustomerController; never from raw user input.
            string searchColumn = searchFilter switch
            {
                "Phone" => "Phone",
                "Email" => "Email",
                _ => "FirstName + ' ' + LastName"
            };

            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string query = $@"SELECT {CustomerColumns} FROM Customers
                                  WHERE {WalkInPredicate}
                                    AND {searchColumn} LIKE @SearchTerm
                                  ORDER BY LastName, FirstName, CustomerID";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");

                    using (SqlDataReader sqlDataReader = await sqlCommand.ExecuteReaderAsync())
                    {
                        while (await sqlDataReader.ReadAsync())
                        {
                            customers.Add(MapCustomer(sqlDataReader));
                        }
                    }
                }
            }

            return customers;
        }

        public async Task<int> AddAsync(CustomerModel customer)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string query = @"INSERT INTO Customers (FirstName, LastName, Phone, Email, LoyaltyPoints)
                                 OUTPUT INSERTED.CustomerID
                                 VALUES (@FirstName, @LastName, @Phone, @Email, @LoyaltyPoints)";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    AddCustomerParameters(sqlCommand, customer);

                    object? result = await sqlCommand.ExecuteScalarAsync();
                    return result == null || result == DBNull.Value ? -1 : Convert.ToInt32(result);
                }
            }
        }

        public async Task<bool> UpdateAsync(CustomerModel customer)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string query = @"UPDATE Customers
                                 SET FirstName = @FirstName,
                                     LastName = @LastName,
                                     Phone = @Phone,
                                     Email = @Email,
                                     LoyaltyPoints = @LoyaltyPoints
                                 WHERE CustomerID = @CustomerID
                                   AND NOT (FirstName = 'Walk-In' AND LastName = 'Customer')";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    AddCustomerParameters(sqlCommand, customer);
                    sqlCommand.Parameters.AddWithValue("@CustomerID", customer.CustomerID);

                    return await sqlCommand.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        public async Task<bool> DeleteAsync(int customerId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
            {
                await sqlConnection.OpenAsync();

                string query = @"DELETE FROM Customers
                                 WHERE CustomerID = @CustomerID
                                   AND NOT (FirstName = 'Walk-In' AND LastName = 'Customer')";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CustomerID", customerId);
                    return await sqlCommand.ExecuteNonQueryAsync() > 0;
                }
            }
        }

        private static CustomerModel MapCustomer(SqlDataReader reader)
        {
            return new CustomerModel
            {
                CustomerID = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                LoyaltyPoints = reader.IsDBNull(reader.GetOrdinal("LoyaltyPoints")) ? null : reader.GetInt32(reader.GetOrdinal("LoyaltyPoints"))
            };
        }

        private static void AddCustomerParameters(SqlCommand command, CustomerModel customer)
        {
            command.Parameters.AddWithValue("@FirstName", customer.FirstName.Trim());
            command.Parameters.AddWithValue("@LastName", customer.LastName.Trim());
            command.Parameters.AddWithValue("@Phone", string.IsNullOrWhiteSpace(customer.Phone) ? DBNull.Value : customer.Phone.Trim());
            command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(customer.Email) ? DBNull.Value : customer.Email.Trim());
            command.Parameters.AddWithValue("@LoyaltyPoints", customer.LoyaltyPoints ?? 0);
        }
    }
}
