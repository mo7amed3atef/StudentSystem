using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Sale
    {
        public int SaleId { get; set; }

        public DateTime Date { get; set; }

        public int ProductId { get; set; }

        public int CustomerId { get; set; }

        public int StoreId { get; set; }
    }
}
