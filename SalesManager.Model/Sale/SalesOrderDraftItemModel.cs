namespace SalesManager.Model.Sale
{
    public class SalesOrderDraftItemModel : MeasuredItem
    {
        protected override int UnitCount => Quantity;
        public int VariantID { get; set; }
        public required string ProductName { get; set; }
        public required string SKU { get; set; }
        public required string VariantDetails { get; set; }
        public int CurrentStock { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal LineTotal { get; set; }
    }
}
