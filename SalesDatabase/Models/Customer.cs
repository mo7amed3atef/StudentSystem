using System;
using System.Collections.Generic;
using System.Text;

namespace SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }

        public string CreditCardNumber { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
    }
}
