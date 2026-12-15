using System.ComponentModel;

namespace SalesManager.Model.Product
{
    public class POSProductModel
    {
        public int VariantID { get; set; }
        public int ProductID { get; set; }
        public required string ProductName { get; set; }
        public required string SKU { get; set; }
        [System.ComponentModel.DisplayName("Unit")]
        public string UnitOfMeasure { get; set; } = "Piece";
        public required string Size { get; set; }
        public required string Color { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
        public required string Category { get; set; }

        // Hidden from the POS grid's auto-generated columns. Note: [Browsable(false)] also
        // makes WinForms ComboBox ignore this as a DisplayMember, so ToString() below is
        // what dropdowns (e.g. the sales order form) actually display.
        [Browsable(false)]
        public string DisplayLabel => $"{ProductName} ({Size}, {Color}) - {SellingPrice:C2} per {UnitOfMeasure} [Stock: {StockQuantity}]";

        public override string ToString() => DisplayLabel;
    }
}
