namespace web2351_22300713.Models
{
    public class OrderDetail
    {
        public int OrderDetailID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Price { get; set; }

        // Navigation
        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
