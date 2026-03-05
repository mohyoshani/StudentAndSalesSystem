using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalesSystem.Models
{
    internal class Sales
    {
        public int SalesId { get; set; }
        public DateTime Date { get; set; }
        public int ProductId { get; set; }
        public int StoreId { get; set; }
        public int CustomerId { get; set; }

        //Navigation properties
        public Product Product { get; set; } =null!;
        public Store Store { get; set; } =null!;
        public Customer Customer { get; set; } =null!;

    }
}
