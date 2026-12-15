namespace SalesManager.Model.Sale
{
    public class SalesReturnRequestItemModel
    {
        public int SaleItemID { get; set; }
        public int Quantity { get; set; }
    }

    public class SalesReturnRequestModel
    {
        public bool IsVoid { get; set; }
        public int SaleID { get; set; }
        public int ProcessedByUserID { get; set; }
        public required string RefundMethod { get; set; }
        public required string Reason { get; set; }
        public List<SalesReturnRequestItemModel> Items { get; set; } = new List<SalesReturnRequestItemModel>();
    }

    public class SalesReturnResultModel
    {
        public int ReturnID { get; set; }
        public decimal RefundAmount { get; set; }
    }
}
