using SalesManager.Model;
using SalesManager.Model.Sale;
using SalesManager.Repository;
using SalesManager.Util;
using Microsoft.Data.SqlClient;

namespace SalesManager.Controller
{
    public class SalesHistoryController
    {
        private const int BusinessRuleErrorNumber = 50000;

        private readonly SalesHistoryRepository _salesHistoryRepository;

        public SalesHistoryController() : this(new SalesHistoryRepository())
        {
        }

        public SalesHistoryController(SalesHistoryRepository salesHistoryRepository)
        {
            _salesHistoryRepository = salesHistoryRepository;
        }

        public async Task<List<SalesHistoryItemModel>> GetHistoryAsync(
            DateTime startDate, DateTime endDate, string? searchTerm = null)
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            ValidateDateRange(startDate, endDate);
            int? processedByUserID = Roles.CanReverseSales(user.Role) ? null : user.UserID;

            return await _salesHistoryRepository.GetHistoryAsync(startDate, endDate, searchTerm, processedByUserID);
        }

        public async Task<SaleDetailsModel?> GetSaleDetailsAsync(int saleID)
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            if (saleID <= 0)
            {
                throw new InvalidOperationException("Please select a sale.");
            }

            await EnsureOwnsSaleAsync(user, saleID);

            return await _salesHistoryRepository.GetSaleDetailsAsync(saleID);
        }

        public async Task<List<SalesReturnModel>> GetReturnsAsync(
            DateTime startDate, DateTime endDate, string? searchTerm = null)
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            ValidateDateRange(startDate, endDate);
            int? processedByUserID = Roles.CanReverseSales(user.Role) ? null : user.UserID;

            return await _salesHistoryRepository.GetReturnsAsync(startDate, endDate, searchTerm, processedByUserID);
        }

        public async Task<List<SalesReturnItemModel>> GetReturnItemsAsync(int returnID)
        {
            UserModel user = SessionUtil.Instance.RequireLogin();
            if (returnID <= 0)
            {
                throw new InvalidOperationException("Please select a return.");
            }

            await EnsureOwnsReturnAsync(user, returnID);

            return await _salesHistoryRepository.GetReturnItemsAsync(returnID);
        }

        public async Task<SalesReturnResultModel> ProcessReturnAsync(
            int saleID, string refundMethod, string reason, List<SalesReturnRequestItemModel> items, bool isVoid = false)
        {
            UserModel user = SessionUtil.Instance.RequireRole(Roles.Admin, Roles.Manager);

            if (saleID <= 0)
            {
                throw new InvalidOperationException("Please select a sale to return.");
            }

            if (!PaymentMethods.IsValid(refundMethod))
            {
                throw new InvalidOperationException("Please select a valid refund method.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new InvalidOperationException("Please provide a reason for the return.");
            }

            if (items == null || items.Count == 0)
            {
                throw new InvalidOperationException("Please select at least one item to return.");
            }

            if (items.Any(i => i.Quantity <= 0))
            {
                throw new InvalidOperationException("Return quantity must be at least 1.");
            }

            if (items.GroupBy(i => i.SaleItemID).Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException("The same sale item cannot appear twice in one return.");
            }

            await EnsureOwnsSaleAsync(user, saleID);

            SalesReturnRequestModel request = new SalesReturnRequestModel
            {
                IsVoid = isVoid,
                SaleID = saleID,
                ProcessedByUserID = user.UserID,
                RefundMethod = refundMethod,
                Reason = reason.Trim(),
                Items = items
            };

            try
            {
                return await _salesHistoryRepository.ProcessReturnAsync(request);
            }
            catch (SqlException ex) when (ex.Number == BusinessRuleErrorNumber)
            {
                throw new InvalidOperationException(ex.Message, ex);
            }
        }

        // Managers and admins may work with any sale; cashiers only with sales they processed themselves.
        // The history/returns lists already filter by owner, but a guessed SaleID must not
        // bypass that filter, so details, return items and returns enforce it here too.
        private async Task EnsureOwnsSaleAsync(UserModel user, int saleID)
        {
            if (Roles.CanReverseSales(user.Role))
            {
                return;
            }

            int? ownerID = await _salesHistoryRepository.GetSaleProcessedByUserIDAsync(saleID);
            if (ownerID != user.UserID)
            {
                throw new UnauthorizedAccessException("You can only work with your own sales.");
            }
        }

        private async Task EnsureOwnsReturnAsync(UserModel user, int returnID)
        {
            if (Roles.CanReverseSales(user.Role))
            {
                return;
            }

            int? ownerID = await _salesHistoryRepository.GetReturnProcessedByUserIDAsync(returnID);
            if (ownerID != user.UserID)
            {
                throw new UnauthorizedAccessException("You can only work with your own sales returns.");
            }
        }

        private static void ValidateDateRange(DateTime startDate, DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                throw new InvalidOperationException("The start date cannot be after the end date.");
            }
        }
    }
}
