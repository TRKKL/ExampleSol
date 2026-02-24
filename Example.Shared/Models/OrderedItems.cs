namespace Example.Shared.Models
{
    public class OrderedItem
    {
        public int OrderId { get; set; }
        public int ProductCode { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
