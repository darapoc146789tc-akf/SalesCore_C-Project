namespace SalesManager.Model.Product
{
    public class ProductModel
    {
        [System.ComponentModel.DisplayName("Selling units")]
        public string SellingUnits { get; set; } = "No variants";
        public int ProductID { get; set; }
        public required string ProductName { get; set; }
        public required string Category { get; set; }
        public string? Supplier { get; set; }
        public required string Status { get; set; }

        public enum StatusOption
        {
            Active,
            Archived
        }
    }
}
