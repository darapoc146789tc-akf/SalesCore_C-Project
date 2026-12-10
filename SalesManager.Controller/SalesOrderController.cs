using SalesManager.Model;
using SalesManager.Model.Product;
using SalesManager.Model.Sale;
using SalesManager.Repository;
using SalesManager.Util;
using Microsoft.Data.SqlClient;

namespace SalesManager.Controller
{
    public class SalesOrderController
    {
        private const int BusinessRuleErrorNumber = 50000;

        private readonly SalesOrderRepository _salesOrderRepository;
        private readonly ProductRepository _productRepository;

        public SalesOrderController() : this(new SalesOrderRepository(), new ProductRepository())
        {
        }

        public SalesOrderController(SalesOrderRepository salesOrderRepository, ProductRepository productRepository)
        {
            _salesOrderRepository = salesOrderRepository;
            _productRepository = productRepository;
        }

        public decimal TaxRate => ConfigurationUtil.GetTaxRate();

        public async Task<List<SalesOrderModel>> GetOrdersAsync()
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            int? createdByUserID = user.Role == Roles.Admin ? null : user.UserID;
            return await _salesOrderRepository.GetOrdersAsync(createdByUserID);
        }

        public async Task<List<SalesOrderItemModel>> GetOrderItemsAsync(int orderID)
        {
            if (orderID <= 0)
            {
                throw new InvalidOperationException("Please select an order.");
            }

            await EnsureOrderAccessAsync(orderID);
            return await _salesOrderRepository.GetOrderItemsAsync(orderID);
        }

        public async Task<List<POSProductModel>> GetAvailableProductsAsync()
        {
            SessionUtil.Instance.RequireLogin();
            return await _productRepository.GetSaleableProductsAsync();
        }

        public async Task<int> CreateOrderAsync(int customerID, List<SalesOrderDraftItemModel> items, string? notes)
        {
            UserModel user = SessionUtil.Instance.RequireRole(Roles.Admin, Roles.Cashier);

            if (customerID <= 0)
            {
                throw new InvalidOperationException("Please select a customer for the sales order.");
            }

            if (items == null || items.Count == 0)
            {
                throw new InvalidOperationException("Please add at least one item to the sales order.");
            }

            foreach (SalesOrderDraftItemModel item in items)
            {
                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException("Order quantity must be at least 1.");
                }

                if (item.Discount < 0m)
                {
                    throw new InvalidOperationException("Order discount cannot be negative.");
                }

                decimal lineTotal = item.Quantity * item.UnitPrice;
                if (item.Discount > lineTotal)
                {
                    throw new InvalidOperationException(
                        $"The discount for {item.ProductName} cannot be more than its line total.");
                }
            }

            if (items.GroupBy(i => i.VariantID).Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException("The same product variant cannot appear twice in one order.");
            }

            SalesOrderRequestModel request = new SalesOrderRequestModel
            {
                CustomerID = customerID,
                CreatedByUserID = user.UserID,
                TaxRate = TaxRate,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                Items = items
            };

            try
            {
                return await _salesOrderRepository.CreateOrderAsync(request);
            }
            catch (SqlException ex) when (ex.Number == BusinessRuleErrorNumber)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        public async Task<(int SaleID, decimal TotalAmount, decimal ChangeDue)> CompleteOrderAsync(
            int orderID, decimal paymentAmount, string paymentMethod)
        {
            UserModel user = await EnsureOrderAccessAsync(orderID);

            SalesOrderModel order = await GetOrderAsync(orderID);
            if (!order.IsPending)
            {
                throw new InvalidOperationException("Only pending orders can be completed.");
            }

            if (!PaymentMethods.IsValid(paymentMethod))
            {
                throw new InvalidOperationException("Please select a valid payment method.");
            }

            if (paymentAmount < order.TotalAmount)
            {
                throw new InvalidOperationException(
                    $"Insufficient payment. Amount due: {order.TotalAmount - paymentAmount:C2}");
            }

            try
            {
                return await _salesOrderRepository.CompleteOrderAsync(orderID, user.UserID, paymentAmount, paymentMethod);
            }
            catch (SqlException ex) when (ex.Number == BusinessRuleErrorNumber)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        public async Task CancelOrderAsync(int orderID)
        {
            UserModel user = await EnsureOrderAccessAsync(orderID);

            SalesOrderModel order = await GetOrderAsync(orderID);
            if (!order.IsPending)
            {
                throw new InvalidOperationException("Only pending orders can be cancelled.");
            }

            try
            {
                await _salesOrderRepository.CancelOrderAsync(orderID, user.UserID);
            }
            catch (SqlException ex) when (ex.Number == BusinessRuleErrorNumber)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        public decimal GetSubtotal(IEnumerable<SalesOrderDraftItemModel> items)
        {
            return items.Sum(i => i.LineTotal);
        }

        public decimal GetTaxAmount(IEnumerable<SalesOrderDraftItemModel> items)
        {
            return Math.Round(GetSubtotal(items) * TaxRate, 2, MidpointRounding.AwayFromZero);
        }

        public decimal GetGrandTotal(IEnumerable<SalesOrderDraftItemModel> items)
        {
            return GetSubtotal(items) + GetTaxAmount(items);
        }

        private async Task<SalesOrderModel> GetOrderAsync(int orderID)
        {
            List<SalesOrderModel> orders = await GetOrdersAsync();
            SalesOrderModel? order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null)
            {
                throw new InvalidOperationException("The selected order was not found.");
            }

            return order;
        }

        private async Task<UserModel> EnsureOrderAccessAsync(int orderID)
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            if (user.Role == Roles.Admin)
            {
                return user;
            }

            List<SalesOrderModel> orders = await _salesOrderRepository.GetOrdersAsync(user.UserID);
            if (!orders.Any(o => o.OrderID == orderID))
            {
                throw new UnauthorizedAccessException("You can only work with your own sales orders.");
            }

            return user;
        }
    }
}
