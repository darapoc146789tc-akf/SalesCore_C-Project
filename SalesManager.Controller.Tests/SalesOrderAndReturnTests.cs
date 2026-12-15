using SalesManager.Model.Sale;
using SalesManager.Repository;
using Microsoft.Data.SqlClient;

namespace SalesManager.Controller.Tests
{
    // Sales orders, returns/refunds and sales history exercised against a scratch database.
    public class SalesOrderAndReturnTests : IClassFixture<ScratchDatabase>
    {
        private readonly ScratchDatabase _db;

        public SalesOrderAndReturnTests(ScratchDatabase db)
        {
            _db = db;
        }

        private async Task<(int UserId, int CustomerId, int VariantId)> SeedAsync()
        {
            await _db.ResetAsync();
            int userId = await _db.SeedUserAsync();
            int customerId = await _db.SeedCustomerAsync();
            int variantId = await _db.SeedVariantAsync(sellingPrice: 100m, stock: 10);
            return (userId, customerId, variantId);
        }

        private static SalesOrderRequestModel Order(int userId, int customerId, int variantId, int quantity, decimal discount = 0m) =>
            new SalesOrderRequestModel
            {
                CustomerID = customerId,
                CreatedByUserID = userId,
                TaxRate = 0.12m,
                Items = new List<SalesOrderDraftItemModel>
                {
                    new SalesOrderDraftItemModel
                    {
                        VariantID = variantId,
                        ProductName = "Test Product",
                        SKU = "TST-001",
                        VariantDetails = "M, Blue",
                        Quantity = quantity,
                        UnitPrice = 100m,
                        Discount = discount,
                        LineTotal = quantity * 100m - discount
                    }
                }
            };

        [ScratchDbFact]
        public async Task SplitReturns_RefundExactlyWhatWasPaidIncludingDiscountAndVat()
        {
            var (cashier, customer, variant) = await SeedAsync();
            var orders = new SalesOrderRepository(_db.ConnectionString);
            int order = await orders.CreateOrderAsync(Order(cashier, customer, variant, 3, 10m));
            var (sale, paid, _) = await orders.CompleteOrderAsync(order, cashier, 350m, "Cash");
            TestData.LoginAs("Manager", await _db.SeedUserAsync("Manager", "supervisor"));
            var history = new SalesHistoryController(new SalesHistoryRepository(_db.ConnectionString));
            decimal refunded = 0;
            for (int i = 0; i < 3; i++)
            {
                var details = (await history.GetSaleDetailsAsync(sale))!;
                var line = Assert.Single(details.Items);
                decimal preview = details.PreviewRefund(line.RefundNet(1));
                var result = await history.ProcessReturnAsync(sale, "Cash", "One unit returned",
                    new() { new() { SaleItemID = line.SaleItemID, Quantity = 1 } });
                Assert.Equal(preview, result.RefundAmount);
                refunded += result.RefundAmount;
            }
            Assert.Equal(paid, refunded);
            Assert.Equal(10, await _db.StockAsync(variant));
            Assert.Equal("Refunded", Assert.Single(await history.GetHistoryAsync(DateTime.Today, DateTime.Today)).Status);
        }

        [ScratchDbFact]
        public async Task Manager_VoidRequiresEntireSaleAndRestoresStockOnce()
        {
            var (cashier, customer, variant) = await SeedAsync();
            var orders = new SalesOrderRepository(_db.ConnectionString);
            int id = await orders.CreateOrderAsync(Order(cashier, customer, variant, 2, 10m));
            var (sale, total, _) = await orders.CompleteOrderAsync(id, cashier, 250m, "Card");
            TestData.LoginAs("Manager", await _db.SeedUserAsync("Manager", "supervisor"));
            var history = new SalesHistoryController(new SalesHistoryRepository(_db.ConnectionString));
            var item = Assert.Single((await history.GetSaleDetailsAsync(sale))!.Items);
            Task<SalesReturnResultModel> Void(int qty) => history.ProcessReturnAsync(sale, "Card", "Duplicate",
                new() { new() { SaleItemID = item.SaleItemID, Quantity = qty } }, isVoid: true);

            await Assert.ThrowsAsync<InvalidOperationException>(() => Void(1));
            Assert.Equal(total, (await Void(2)).RefundAmount);
            await Assert.ThrowsAsync<InvalidOperationException>(() => Void(2));
            Assert.Equal(10, await _db.StockAsync(variant));
            Assert.Equal("Voided", Assert.Single(await history.GetHistoryAsync(DateTime.Today, DateTime.Today)).Status);
            Assert.Empty(await new SalesRepository(_db.ConnectionString).GetSalesReportAsync(DateTime.Today, DateTime.Today));
        }

        [ScratchDbFact]
        public async Task Order_Create_StoresPendingOrderWithTax()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository repository = new SalesOrderRepository(_db.ConnectionString);

            int orderId = await repository.CreateOrderAsync(Order(userId, customerId, variantId, 2));

            Assert.Equal(1, await _db.CountAsync("SalesOrders"));
            Assert.Equal("Pending", await _db.ScalarAsync<string>("SELECT Status FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            Assert.Equal(224m, await _db.ScalarAsync<decimal>("SELECT TotalAmount FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            Assert.Equal(24m, await _db.ScalarAsync<decimal>("SELECT TaxAmount FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            Assert.Equal(0, await _db.CountAsync("Sales"));

            List<SalesOrderItemModel> items = await repository.GetOrderItemsAsync(orderId);
            Assert.Single(items);
            Assert.Equal(2, items[0].Quantity);
            Assert.Equal(200m, items[0].SubTotal);
        }

        [ScratchDbFact]
        public async Task Order_Complete_CreatesSaleAndPaymentRecords()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository repository = new SalesOrderRepository(_db.ConnectionString);
            int orderId = await repository.CreateOrderAsync(Order(userId, customerId, variantId, 2));

            (int saleId, decimal total, decimal change) =
                await repository.CompleteOrderAsync(orderId, userId, 250m, "Card");

            Assert.Equal(224m, total);
            Assert.Equal(26m, change);
            Assert.Equal(8, await _db.StockAsync(variantId));
            Assert.Equal("Completed", await _db.ScalarAsync<string>("SELECT Status FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            Assert.Equal(saleId, await _db.ScalarAsync<int>("SELECT SaleID FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            Assert.Equal("Card", await _db.ScalarAsync<string>("SELECT PaymentMethod FROM Sales WHERE SaleID = @Id", ("@Id", saleId)));
            Assert.Equal(250m, await _db.ScalarAsync<decimal>("SELECT PaymentAmount FROM Sales WHERE SaleID = @Id", ("@Id", saleId)));
            Assert.Equal(26m, await _db.ScalarAsync<decimal>("SELECT ChangeDue FROM Sales WHERE SaleID = @Id", ("@Id", saleId)));
        }

        [ScratchDbFact]
        public async Task Order_CompleteWithInsufficientPayment_IsRejected()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository repository = new SalesOrderRepository(_db.ConnectionString);
            int orderId = await repository.CreateOrderAsync(Order(userId, customerId, variantId, 1));

            await Assert.ThrowsAsync<SqlException>(
                () => repository.CompleteOrderAsync(orderId, userId, 50m, "Cash"));

            Assert.Equal(10, await _db.StockAsync(variantId));
            Assert.Equal(0, await _db.CountAsync("Sales"));
            Assert.Equal("Pending", await _db.ScalarAsync<string>("SELECT Status FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
        }

        [ScratchDbFact]
        public async Task Order_Cancel_MarksPendingOrderCancelled()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository repository = new SalesOrderRepository(_db.ConnectionString);
            int orderId = await repository.CreateOrderAsync(Order(userId, customerId, variantId, 1));

            await repository.CancelOrderAsync(orderId, userId);

            Assert.Equal("Cancelled", await _db.ScalarAsync<string>("SELECT Status FROM SalesOrders WHERE OrderID = @Id", ("@Id", orderId)));
            await Assert.ThrowsAsync<SqlException>(
                () => repository.CompleteOrderAsync(orderId, userId, 112m, "Cash"));
        }

        [ScratchDbFact]
        public async Task Return_RestocksAndRefundsProportionalTax()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository orders = new SalesOrderRepository(_db.ConnectionString);
            SalesHistoryRepository history = new SalesHistoryRepository(_db.ConnectionString);

            int orderId = await orders.CreateOrderAsync(Order(userId, customerId, variantId, 2));
            (int saleId, _, _) = await orders.CompleteOrderAsync(orderId, userId, 224m, "Cash");
            int saleItemId = await _db.ScalarAsync<int>(
                "SELECT TOP 1 SaleItemID FROM SalesItems WHERE SaleID = @SaleId", ("@SaleId", saleId));

            SalesReturnResultModel result = await history.ProcessReturnAsync(new SalesReturnRequestModel
            {
                SaleID = saleId,
                ProcessedByUserID = await _db.SeedUserAsync("Manager", "manager"),
                RefundMethod = "Cash",
                Reason = "Wrong size",
                Items = new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                }
            });

            Assert.Equal(112m, result.RefundAmount);
            Assert.Equal(9, await _db.StockAsync(variantId));
            Assert.Equal(1, await _db.CountAsync("SalesReturns"));
            Assert.Equal(1, await _db.CountAsync("SalesReturnItems"));
            Assert.Equal(1, await _db.ScalarAsync<int>(
                "SELECT QuantityChange FROM Inventory WHERE Reason = 'Sale Return' AND TransactionReferenceID = @Id",
                ("@Id", result.ReturnID)));

            SaleDetailsModel? details = await history.GetSaleDetailsAsync(saleId);
            Assert.NotNull(details);
            Assert.Equal(112m, details!.RefundedAmount);
            Assert.Single(details.Items);
            Assert.Equal(1, details.Items[0].RefundedQuantity);
            Assert.Equal(1, details.Items[0].ReturnableQuantity);
        }

        [ScratchDbFact]
        public async Task Return_ExceedingReturnableQuantity_IsRejected()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository orders = new SalesOrderRepository(_db.ConnectionString);
            SalesHistoryRepository history = new SalesHistoryRepository(_db.ConnectionString);

            int orderId = await orders.CreateOrderAsync(Order(userId, customerId, variantId, 1));
            (int saleId, _, _) = await orders.CompleteOrderAsync(orderId, userId, 112m, "Cash");
            int saleItemId = await _db.ScalarAsync<int>(
                "SELECT TOP 1 SaleItemID FROM SalesItems WHERE SaleID = @SaleId", ("@SaleId", saleId));

            await Assert.ThrowsAsync<SqlException>(async () => await history.ProcessReturnAsync(new SalesReturnRequestModel
            {
                SaleID = saleId,
                ProcessedByUserID = await _db.SeedUserAsync("Manager", "manager"),
                RefundMethod = "Cash",
                Reason = "Damaged",
                Items = new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 2 }
                }
            }));

            Assert.Equal(0, await _db.CountAsync("SalesReturns"));
            Assert.Equal(9, await _db.StockAsync(variantId));
        }

        [ScratchDbFact]
        public async Task History_ReportsInvoiceNumberAndRefundStatus()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository orders = new SalesOrderRepository(_db.ConnectionString);
            SalesHistoryRepository history = new SalesHistoryRepository(_db.ConnectionString);

            int orderId = await orders.CreateOrderAsync(Order(userId, customerId, variantId, 1));
            (int saleId, _, _) = await orders.CompleteOrderAsync(orderId, userId, 112m, "GCash");
            int saleItemId = await _db.ScalarAsync<int>(
                "SELECT TOP 1 SaleItemID FROM SalesItems WHERE SaleID = @SaleId", ("@SaleId", saleId));

            await history.ProcessReturnAsync(new SalesReturnRequestModel
            {
                SaleID = saleId,
                ProcessedByUserID = await _db.SeedUserAsync("Manager", "manager"),
                RefundMethod = "GCash",
                Reason = "Changed mind",
                Items = new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                }
            });

            List<SalesHistoryItemModel> rows = await history.GetHistoryAsync(
                DateTime.Today.AddDays(-1), DateTime.Today, "INV-");
            SalesHistoryItemModel row = Assert.Single(rows);

            Assert.Equal(saleId, row.SaleID);
            Assert.Equal($"INV-{saleId:000000}", row.InvoiceNumber);
            Assert.Equal("GCash", row.PaymentMethod);
            Assert.Equal(112m, row.RefundedAmount);
            Assert.Equal("Refunded", row.Status);
            Assert.Equal(0m, row.NetAmount);
        }

        [ScratchDbFact]
        public async Task Return_WithoutReason_IsRejected()
        {
            (int userId, int customerId, int variantId) = await SeedAsync();
            SalesOrderRepository orders = new SalesOrderRepository(_db.ConnectionString);
            SalesHistoryRepository history = new SalesHistoryRepository(_db.ConnectionString);

            int orderId = await orders.CreateOrderAsync(Order(userId, customerId, variantId, 1));
            (int saleId, _, _) = await orders.CompleteOrderAsync(orderId, userId, 112m, "Cash");
            int saleItemId = await _db.ScalarAsync<int>(
                "SELECT TOP 1 SaleItemID FROM SalesItems WHERE SaleID = @SaleId", ("@SaleId", saleId));

            await Assert.ThrowsAsync<SqlException>(async () => await history.ProcessReturnAsync(new SalesReturnRequestModel
            {
                SaleID = saleId,
                ProcessedByUserID = await _db.SeedUserAsync("Manager", "manager"),
                RefundMethod = "Cash",
                Reason = "   ",
                Items = new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                }
            }));

            Assert.Equal(0, await _db.CountAsync("SalesReturns"));
        }

        [ScratchDbFact]
        public async Task SalesHistory_Cashier_CannotWorkWithAnotherCashiersSale()
        {
            (int ownerId, int customerId, int variantId) = await SeedAsync();
            int otherCashierId = await _db.SeedUserAsync("Cashier", "till2");

            SalesOrderRepository orders = new SalesOrderRepository(_db.ConnectionString);
            SalesHistoryRepository history = new SalesHistoryRepository(_db.ConnectionString);
            SalesHistoryController controller = new SalesHistoryController(history);

            int orderId = await orders.CreateOrderAsync(Order(ownerId, customerId, variantId, 2));
            (int saleId, _, _) = await orders.CompleteOrderAsync(orderId, ownerId, 224m, "Cash");
            int saleItemId = await _db.ScalarAsync<int>(
                "SELECT TOP 1 SaleItemID FROM SalesItems WHERE SaleID = @SaleId", ("@SaleId", saleId));

            SalesReturnResultModel ownerReturn = await history.ProcessReturnAsync(new SalesReturnRequestModel
            {
                SaleID = saleId,
                ProcessedByUserID = await _db.SeedUserAsync("Manager", "manager"),
                RefundMethod = "Cash",
                Reason = "Wrong size",
                Items = new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                }
            });

            // Another cashier must not view the invoice, the return, or refund the sale,
            // even though she can guess the IDs.
            TestData.LoginAsCashier(otherCashierId);

            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => controller.GetSaleDetailsAsync(saleId));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => controller.GetReturnItemsAsync(ownerReturn.ReturnID));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => controller.ProcessReturnAsync(
                saleId, "Cash", "Wrong size",
                new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                }));

            Assert.Equal(1, await _db.CountAsync("SalesReturns"));
            Assert.Equal(9, await _db.StockAsync(variantId));

            // The owning cashier keeps read access.
            TestData.LoginAsCashier(ownerId);

            Assert.NotNull(await controller.GetSaleDetailsAsync(saleId));
            Assert.Single(await controller.GetReturnItemsAsync(ownerReturn.ReturnID));

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                controller.ProcessReturnAsync(saleId, "Cash", "Correction", new(), isVoid: true));
            TestData.LoginAs("Manager", await _db.SeedUserAsync("Manager", "manager2"));
            SalesReturnResultModel finalReturn = await controller.ProcessReturnAsync(
                saleId, "Cash", "Wrong size",
                new List<SalesReturnRequestItemModel>
                {
                    new SalesReturnRequestItemModel { SaleItemID = saleItemId, Quantity = 1 }
                });

            Assert.Equal(112m, finalReturn.RefundAmount);
            Assert.Equal(2, await _db.CountAsync("SalesReturns"));
            Assert.Equal(10, await _db.StockAsync(variantId));

            // An admin can view any cashier's sale and returns.
            TestData.LoginAsAdmin();

            Assert.NotNull(await controller.GetSaleDetailsAsync(saleId));
            Assert.Single(await controller.GetReturnItemsAsync(ownerReturn.ReturnID));
        }
    }
}
