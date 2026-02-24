using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Example.Shared.Models
{
    public class Product
    {
        [Key] public int ProductCode { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Price { get; set; }
        public ICollection<OrderedItem> OrderedItems { get; set; } = new HashSet<OrderedItem>();
    }
}
