namespace SalesManager.Model.Sale
{
    public class SaleDetailItemModel : MeasuredItem
    {
        protected override int UnitCount => Quantity;
        public int SaleItemID { get; set; }
        public int VariantID { get; set; }
        public required string ProductName { get; set; }
        public required string SKU { get; set; }
        public required string VariantDetails { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal SubTotal { get; set; }
        public int RefundedQuantity { get; set; }
        public decimal RefundedNet { get; set; }
        public int ReturnableQuantity { get; set; }

        public decimal RefundNet(int quantity) => quantity <= 0 ? 0 :
            Math.Round(SubTotal * (RefundedQuantity + quantity) / Quantity, 2, MidpointRounding.AwayFromZero) - RefundedNet;
    }
}
