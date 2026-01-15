namespace Entity.Requests
{
    public class CreateProductRequest
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int SupplierId { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
    }
}
