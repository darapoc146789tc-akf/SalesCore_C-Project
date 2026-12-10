namespace SalesManager.Model.Sale
{
    public class SalesOrderModel
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public required string CustomerName { get; set; }
        public required string CreatedBy { get; set; }
        public required string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public int? SaleID { get; set; }
        public int ItemCount { get; set; }

        public bool IsPending => Status.Equals("Pending", StringComparison.OrdinalIgnoreCase);
        public string OrderNumber => $"SO-{OrderID:000000}";
    }
}
