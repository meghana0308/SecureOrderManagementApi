namespace SecureOrderManagementApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string ItemName { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }  // new column
        public decimal TotalAmount => Quantity * UnitPrice; // computed
        public string? UserName { get; set; }
    }
}

