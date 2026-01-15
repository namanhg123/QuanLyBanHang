using System;
using System.Collections.Generic;

namespace Entity.Entities
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        public string InvoiceCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int? CustomerId { get; set; }
        public Customer Customer { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        public decimal TotalAmount { get; set; }

        public ICollection<InvoiceItem> InvoiceItems { get; set; }
    }
}
