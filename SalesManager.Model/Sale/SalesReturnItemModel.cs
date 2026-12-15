namespace SalesManager.Model.Sale
{
    public class SalesReturnItemModel : MeasuredItem
    {
        protected override int UnitCount => Quantity;
        public int ReturnItemID { get; set; }
        public int SaleItemID { get; set; }
        public required string ProductName { get; set; }
        public required string SKU { get; set; }
        public required string VariantDetails { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal RefundAmount { get; set; }
    }
}
