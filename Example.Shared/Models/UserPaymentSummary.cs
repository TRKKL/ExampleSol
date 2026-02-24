using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example.Shared.Models
{
    public class UserPaymentSummary
    {

        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public decimal Total { get; set; }
    }
}
