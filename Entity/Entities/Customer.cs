using System.ComponentModel.DataAnnotations;

namespace Entity.Entities
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }

        [MaxLength(20)]
        public string PhoneNumber { get; set; }

        public string? Address { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
