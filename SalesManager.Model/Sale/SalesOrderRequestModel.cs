namespace SalesManager.Model.Sale
{
    public class SalesOrderRequestModel
    {
        public int CustomerID { get; set; }
        public int CreatedByUserID { get; set; }
        public decimal TaxRate { get; set; }
        public string? Notes { get; set; }
        public List<SalesOrderDraftItemModel> Items { get; set; } = new List<SalesOrderDraftItemModel>();
    }
}
