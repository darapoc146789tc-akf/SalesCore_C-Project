namespace SalesManager.Model.Sale
{
    public class SaleDetailsModel
    {
        public int SaleID { get; set; }
        public required string InvoiceNumber { get; set; }
        public DateTime SaleDate { get; set; }
        public int CustomerID { get; set; }
        public required string CustomerName { get; set; }
        public required string Cashier { get; set; }
        public required string PaymentMethod { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal ChangeDue { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal RefundedAmount { get; set; }
        public List<SaleDetailItemModel> Items { get; set; } = new List<SaleDetailItemModel>();

        public decimal NetTotal => Subtotal - TotalDiscount;
        public decimal RemainingRefundable => TotalAmount - RefundedAmount;
    }
}
