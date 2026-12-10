namespace SalesManager.Model.Sale
{
    public class SalesHistoryItemModel
    {
        public int SaleID { get; set; }
        public required string InvoiceNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public required string CustomerName { get; set; }
        public required string Cashier { get; set; }
        public required string PaymentMethod { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal ChangeDue { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public int ItemCount { get; set; }
        public decimal RefundedAmount { get; set; }
        public required string Status { get; set; }

        public decimal NetAmount => TotalAmount - RefundedAmount;
    }
}
