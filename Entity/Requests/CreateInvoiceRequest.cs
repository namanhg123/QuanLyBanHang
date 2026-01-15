using System.Collections.Generic;

namespace Entity.Requests
{
    public class CreateInvoiceRequest
    {
        public string InvoiceCode { get; set; }
        public int EmployeeId { get; set; }
        //public int? CustomerId { get; set; }
        public string CustomerPhone { get; set; }

        public List<CreateInvoiceItemRequest> Items { get; set; }
    }

    public class CreateInvoiceItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
