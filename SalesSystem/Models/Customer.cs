using System;
using System.Collections.Generic;
using System.Text;

namespace SalesSystem.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CreditCardNumber { get; set; }
        public string Email { get; set; }
    }
}
