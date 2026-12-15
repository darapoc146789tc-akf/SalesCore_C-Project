namespace SalesManager.Model.Product
{
    public class ProductStockAlertModel : MeasuredItem
    {
        protected override int UnitCount => StockQuantity;
        [System.ComponentModel.Browsable(false)]
        public int StockQuantity { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
