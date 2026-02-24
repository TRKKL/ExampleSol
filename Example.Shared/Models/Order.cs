using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Example.Shared.Models
{
    public class Order
    {
        [Key] public int OrderId { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public Users User { get; set; } = null!;
        public ICollection<OrderedItem> Items { get; set; } = new HashSet<OrderedItem>();
    }
}
