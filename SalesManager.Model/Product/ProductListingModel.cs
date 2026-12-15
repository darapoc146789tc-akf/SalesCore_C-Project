namespace SalesManager.Model.Product
{
    public class ProductListingModel : MeasuredItem
    {
        protected override int UnitCount => StockQuantity;
        public int ProductID { get; set; }
        public int VariantID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public decimal SellingPrice { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Supplier { get; set; } = string.Empty;
    }
}
