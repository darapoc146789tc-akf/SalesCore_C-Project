namespace SalesManager.Model.Sale
{
    public class SalesReceiptModel
    {
        public int SaleId { get; set; }
        public string? CustomerName { get; set; }
        public List<SalesCartModel> Items { get; set; } = new List<SalesCartModel>();
        public decimal PaymentAmount { get; set; }
        public decimal ChangeDue { get; set; }
        public decimal TaxRate { get; set; }
        public string PaymentMethod { get; set; } = "Cash";
        public string InvoiceNumber => $"INV-{SaleId:000000}";
        public decimal Subtotal => Items.Sum(item => item.Quantity * item.UnitPrice);
        public decimal TotalDiscount => Items.Sum(item => item.Discount);
        public decimal NetSubtotal => Math.Max(0m, Subtotal - TotalDiscount);
        public decimal TaxAmount => Math.Round(NetSubtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
        public decimal GrandTotal => NetSubtotal + TaxAmount;
        public int TotalItems => Items.Sum(item => item.Quantity);
        public decimal DiscountRate => Subtotal > 0 ? TotalDiscount / Subtotal * 100 : 0m;
    }
}
