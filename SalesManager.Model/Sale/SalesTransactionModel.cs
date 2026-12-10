namespace SalesManager.Model.Sale
{
    public class SalesTransactionModel
    {
        public int CustomerID { get; set; }
        public int ProcessedByUserID { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal ChangeDue { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public List<SalesItemModel> Items { get; set; } = new List<SalesItemModel>();
    }
}
