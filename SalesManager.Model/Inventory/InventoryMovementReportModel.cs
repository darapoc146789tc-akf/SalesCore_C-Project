namespace SalesManager.Model.Inventory
{
    public class InventoryMovementReportModel
    {
        public DateTime ChangeDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int QuantityChange { get; set; }
        public string ProcessedBy { get; set; } = string.Empty;
        public int? TransactionReferenceID { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        [System.ComponentModel.DisplayName("Unit")]
        public string UnitOfMeasure { get; set; } = "Piece";
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string VariantDetails { get; set; } = string.Empty;
    }
}
