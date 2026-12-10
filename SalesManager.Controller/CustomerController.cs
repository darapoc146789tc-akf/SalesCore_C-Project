using SalesManager.Model;
using SalesManager.Repository;
using SalesManager.Util;
using Microsoft.Data.SqlClient;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace SalesManager.Controller
{
    public class CustomerController
    {
        private const int MaxNameLength = 50;
        private const int MaxPhoneLength = 15;
        private const int MaxEmailLength = 100;

        private readonly CustomerRepository _customerRepository;

        public CustomerController() : this(new CustomerRepository())
        {
        }

        public CustomerController(CustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerModel> GetWalkInCustomerAsync()
        {
            SessionUtil.Instance.RequireLogin();
            CustomerModel? walkInCustomer = await _customerRepository.GetWalkInCustomerAsync();
            if (walkInCustomer == null)
            {
                throw new InvalidOperationException("Walk-in customer record not found in the database.");
            }

            return walkInCustomer;
        }

        // Cashiers need the customer list at the POS, so reading only requires a login.
        public async Task<List<CustomerModel>> GetCustomersAsync(bool includeWalkIn = false)
        {
            SessionUtil.Instance.RequireLogin();
            return await _customerRepository.GetAllAsync(includeWalkIn);
        }

        public async Task<CustomerModel> GetCustomerByIdAsync(int customerId)
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);

            if (customerId <= 0)
            {
                throw new InvalidOperationException("Please select a valid customer.");
            }

            CustomerModel? customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new InvalidOperationException("The selected customer no longer exists.");
            }

            return customer;
        }

        public async Task<List<CustomerModel>> SearchCustomersAsync(string searchTerm, string searchFilter)
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);

            if (string.IsNullOrWhiteSpace(searchTerm) || string.IsNullOrWhiteSpace(searchFilter))
            {
                throw new InvalidOperationException("Please select both a search term and a search filter.");
            }

            return await _customerRepository.SearchAsync(searchTerm.Trim(), searchFilter.Trim());
        }

        public async Task<int> AddCustomerAsync(CustomerModel customer)
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);
            NormalizeAndValidate(customer);

            try
            {
                int customerId = await _customerRepository.AddAsync(customer);
                if (customerId <= 0)
                {
                    throw new InvalidOperationException("Customer could not be added. Please try again.");
                }

                customer.CustomerID = customerId;
                return customerId;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw DuplicateCustomerException(ex);
            }
        }

        public async Task EditCustomerAsync(CustomerModel customer)
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);

            if (customer.CustomerID <= 0)
            {
                throw new InvalidOperationException("Please select a valid customer to edit.");
            }

            NormalizeAndValidate(customer);

            try
            {
                bool updated = await _customerRepository.UpdateAsync(customer);
                if (!updated)
                {
                    throw new InvalidOperationException("The customer no longer exists or is a protected system record.");
                }
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw DuplicateCustomerException(ex);
            }
        }

        public async Task DeleteCustomerAsync(int customerId)
        {
            SessionUtil.Instance.RequireRole(Roles.Admin);

            if (customerId <= 0)
            {
                throw new InvalidOperationException("Please select a valid customer to delete.");
            }

            try
            {
                bool deleted = await _customerRepository.DeleteAsync(customerId);
                if (!deleted)
                {
                    throw new InvalidOperationException("The customer no longer exists or is a protected system record.");
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "This customer has existing sales and cannot be deleted. Edit the customer instead.", ex);
            }
        }

        private static void NormalizeAndValidate(CustomerModel customer)
        {
            customer.FirstName = (customer.FirstName ?? string.Empty).Trim();
            customer.LastName = (customer.LastName ?? string.Empty).Trim();
            customer.Phone = string.IsNullOrWhiteSpace(customer.Phone) ? null : customer.Phone.Trim();
            customer.Email = string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email.Trim();

            if (customer.FirstName.Length == 0 || customer.LastName.Length == 0)
            {
                throw new InvalidOperationException("First name and last name are required.");
            }

            if (customer.FirstName.Length > MaxNameLength || customer.LastName.Length > MaxNameLength)
            {
                throw new InvalidOperationException($"First name and last name cannot exceed {MaxNameLength} characters.");
            }

            if (customer.Phone != null)
            {
                if (customer.Phone.Length > MaxPhoneLength)
                {
                    throw new InvalidOperationException($"Phone number cannot exceed {MaxPhoneLength} characters.");
                }

                if (!Regex.IsMatch(customer.Phone, @"^[0-9+\-\s()]+$"))
                {
                    throw new InvalidOperationException("Phone number can only contain digits, spaces, +, -, and parentheses.");
                }
            }

            if (customer.Email != null)
            {
                if (customer.Email.Length > MaxEmailLength)
                {
                    throw new InvalidOperationException($"Email cannot exceed {MaxEmailLength} characters.");
                }

                if (!MailAddress.TryCreate(customer.Email, out _))
                {
                    throw new InvalidOperationException("Please enter a valid email address.");
                }
            }

            if (customer.LoyaltyPoints is < 0)
            {
                throw new InvalidOperationException("Loyalty points cannot be negative.");
            }
        }

        private static InvalidOperationException DuplicateCustomerException(SqlException ex)
        {
            if (ex.Message.Contains("UX_Customers_Phone", StringComparison.OrdinalIgnoreCase))
            {
                return new InvalidOperationException("A customer with this phone number already exists.", ex);
            }

            if (ex.Message.Contains("UX_Customers_Email", StringComparison.OrdinalIgnoreCase))
            {
                return new InvalidOperationException("A customer with this email address already exists.", ex);
            }

            return new InvalidOperationException("A customer with the same phone number or email already exists.", ex);
        }
    }
}
