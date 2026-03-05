using System;
using System.Collections.Generic;
using System.Text;

namespace SalesSystem.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string ProductDescription { get; set; }
        public int Quantity { get; set; }
    }
}
