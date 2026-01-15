using System.Collections.Generic;

namespace Entity.Entities
{
    public class Supplier
    {
        public int SupplierId { get; set; }

        public string SupplierCode { get; set; }
        public string SupplierName { get; set; }

        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Product> Products { get; set; }
    }
}
