namespace SalesManager.Model.Inventory
{
    public class InventoryStockReportModel
    {
        public string SKU { get; set; } = string.Empty;
        [System.ComponentModel.DisplayName("Unit")]
        public string UnitOfMeasure { get; set; } = "Piece";
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string VariantDetails { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public int ReorderLevel { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
