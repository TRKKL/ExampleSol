using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example.Shared.Models
{
    public class CreateOrder
    {

        public string Name { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
    }
}
