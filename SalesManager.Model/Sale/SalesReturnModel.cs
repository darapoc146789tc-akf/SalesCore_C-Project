namespace SalesManager.Model.Sale
{
    public class SalesReturnModel
    {
        public int ReturnID { get; set; }
        public required string ReturnNumber { get; set; }
        public DateTime ReturnDate { get; set; }
        public int SaleID { get; set; }
        public required string InvoiceNumber { get; set; }
        public required string CustomerName { get; set; }
        public required string ProcessedBy { get; set; }
        public decimal RefundAmount { get; set; }
        public required string RefundMethod { get; set; }
        public required string Reason { get; set; }
        public int ItemCount { get; set; }
    }
}
