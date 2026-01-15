namespace Entity.Entities
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductCode { get; set; }
        public string ProductName { get; set; }

        public int SupplierId { get; set; }
        public Supplier Supplier { get; set; }

        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
