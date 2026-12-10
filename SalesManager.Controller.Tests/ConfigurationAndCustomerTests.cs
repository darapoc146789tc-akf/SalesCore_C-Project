using SalesManager.Model;
using SalesManager.Repository;
using SalesManager.Util;

namespace SalesManager.Controller.Tests
{
    public class ConfigurationUtilTests
    {
        private const string ConnectionStringVariable = ConfigurationUtil.CONNECTION_STRING_ENVIRONMENT_VARIABLE;
        private const string ProfileVariable = ConfigurationUtil.PROFILE_ENVIRONMENT_VARIABLE;

        private static void WithEnvironment(string? connectionString, string? profile, Action assertions)
        {
            string? originalConnectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable);
            string? originalProfile = Environment.GetEnvironmentVariable(ProfileVariable);
            try
            {
                Environment.SetEnvironmentVariable(ConnectionStringVariable, connectionString);
                Environment.SetEnvironmentVariable(ProfileVariable, profile);
                assertions();
            }
            finally
            {
                Environment.SetEnvironmentVariable(ConnectionStringVariable, originalConnectionString);
                Environment.SetEnvironmentVariable(ProfileVariable, originalProfile);
            }
        }

        [Fact]
        public void GetConnectionString_PrefersTheEnvironmentVariable()
        {
            WithEnvironment("Server=example;Database=Other;", "SqlExpress", () =>
                Assert.Equal("Server=example;Database=Other;", ConfigurationUtil.GetConnectionString()));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void GetConnectionString_FallsBackToTheAppConfigProfile(string? blank)
        {
            WithEnvironment(blank, blank, () =>
                Assert.Contains(@"(localdb)\MSSQLLocalDB", ConfigurationUtil.GetConnectionString()));
        }

        [Fact]
        public void GetConnectionString_ProfileVariableSelectsAnAppConfigEntry()
        {
            WithEnvironment(null, "SqlExpress", () =>
            {
                string connectionString = ConfigurationUtil.GetConnectionString();
                Assert.Contains(@".\SQLEXPRESS", connectionString);
                Assert.Contains("Initial Catalog=SalesManager.DB", connectionString);
            });
        }

        [Fact]
        public void GetConnectionString_UnknownProfile_ListsTheAvailableOnes()
        {
            WithEnvironment(null, "Nope", () =>
            {
                Exception ex = Assert.ThrowsAny<Exception>(() => ConfigurationUtil.GetConnectionString());
                Assert.Contains("Nope", ex.Message);
                Assert.Contains("LocalDb", ex.Message);
                Assert.Contains("SqlExpress", ex.Message);
            });
        }

        [Fact]
        public void GetTaxRate_ReadsTheConfiguredRate()
        {
            Assert.Equal(0.12m, ConfigurationUtil.GetTaxRate());
        }
    }

    public class CustomerControllerValidationTests
    {
        private readonly CustomerController _controller = new CustomerController();

        public CustomerControllerValidationTests()
        {
            TestData.LoginAsAdmin();
        }

        private static CustomerModel Customer() => new CustomerModel
        {
            FirstName = "Maria",
            LastName = "Santos",
            Phone = "09171234567",
            Email = "maria@example.test",
            LoyaltyPoints = 0
        };

        [Theory]
        [InlineData("", "Santos")]
        [InlineData("Maria", "")]
        [InlineData("   ", "Santos")]
        public async Task AddCustomerAsync_BlankName_Throws(string firstName, string lastName)
        {
            CustomerModel customer = Customer();
            customer.FirstName = firstName;
            customer.LastName = lastName;

            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.AddCustomerAsync(customer));
        }

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("maria@")]
        public async Task AddCustomerAsync_InvalidEmail_Throws(string email)
        {
            CustomerModel customer = Customer();
            customer.Email = email;

            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.AddCustomerAsync(customer));
        }

        [Theory]
        [InlineData("abc")]
        [InlineData("0917-ABC-1234")]
        public async Task AddCustomerAsync_InvalidPhone_Throws(string phone)
        {
            CustomerModel customer = Customer();
            customer.Phone = phone;

            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.AddCustomerAsync(customer));
        }

        [Fact]
        public async Task AddCustomerAsync_NegativeLoyaltyPoints_Throws()
        {
            CustomerModel customer = Customer();
            customer.LoyaltyPoints = -1;

            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.AddCustomerAsync(customer));
        }
    }

    public class CustomerControllerIntegrationTests : IClassFixture<ScratchDatabase>
    {
        private readonly ScratchDatabase _db;

        public CustomerControllerIntegrationTests(ScratchDatabase db)
        {
            _db = db;
        }

        private CustomerController Controller() => new CustomerController(new CustomerRepository(_db.ConnectionString));

        [ScratchDbFact]
        public async Task WalkInCustomer_IsFoundByNameNotByID()
        {
            await _db.ResetAsync();
            await _db.SeedCustomerAsync("Maria", "Santos");
            int walkInId = await _db.SeedCustomerAsync();
            TestData.LoginAsCashier();

            CustomerModel customer = await Controller().GetWalkInCustomerAsync();

            Assert.Equal(walkInId, customer.CustomerID);
            Assert.NotEqual(1, customer.CustomerID);
            Assert.Equal("Walk-In", customer.FirstName);
        }

        [ScratchDbFact]
        public async Task WalkInCustomer_MissingRecord_Throws()
        {
            await _db.ResetAsync();
            await _db.SeedCustomerAsync("Maria", "Santos");
            TestData.LoginAsCashier();

            await Assert.ThrowsAsync<InvalidOperationException>(() => Controller().GetWalkInCustomerAsync());
        }

        [ScratchDbFact]
        public async Task AddSearchEditDelete_RoundTrips()
        {
            await _db.ResetAsync();
            TestData.LoginAsAdmin();
            CustomerController controller = Controller();

            int customerId = await controller.AddCustomerAsync(new CustomerModel
            {
                FirstName = "Maria",
                LastName = "Santos",
                Phone = "09171234567",
                Email = "maria@example.test",
                LoyaltyPoints = 10
            });

            List<CustomerModel> allCustomers = await controller.GetCustomersAsync();
            CustomerModel added = Assert.Single(allCustomers);
            Assert.Equal(customerId, added.CustomerID);

            List<CustomerModel> searchResults = await controller.SearchCustomersAsync("Maria", "Name");
            Assert.Single(searchResults);

            added.LastName = "Dela Cruz";
            added.Phone = "09181234567";
            await controller.EditCustomerAsync(added);

            CustomerModel updated = await controller.GetCustomerByIdAsync(customerId);
            Assert.Equal("Dela Cruz", updated.LastName);
            Assert.Equal("09181234567", updated.Phone);

            await controller.DeleteCustomerAsync(customerId);
            Assert.Empty(await controller.GetCustomersAsync());
        }

        [ScratchDbFact]
        public async Task WalkInCustomer_IsHiddenFromTheManagementList()
        {
            await _db.ResetAsync();
            await _db.SeedCustomerAsync();
            await _db.SeedCustomerAsync("Maria", "Santos");
            TestData.LoginAsAdmin();

            List<CustomerModel> customers = await Controller().GetCustomersAsync();

            CustomerModel customer = Assert.Single(customers);
            Assert.Equal("Maria", customer.FirstName);
        }

        [ScratchDbFact]
        public async Task AddCustomer_DuplicatePhone_ThrowsFriendlyError()
        {
            await _db.ResetAsync();
            TestData.LoginAsAdmin();
            CustomerController controller = Controller();

            await controller.AddCustomerAsync(new CustomerModel
            {
                FirstName = "Maria",
                LastName = "Santos",
                Phone = "09171234567"
            });

            InvalidOperationException ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => controller.AddCustomerAsync(new CustomerModel
                {
                    FirstName = "Jose",
                    LastName = "Rizal",
                    Phone = "09171234567"
                }));

            Assert.Contains("phone number already exists", ex.Message);
        }
    }
}
