namespace SalesManager.Model.Inventory
{
    public class InventoryStockReportModel : MeasuredItem
    {
        protected override int UnitCount => StockQuantity;
        public string SKU { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string VariantDetails { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
