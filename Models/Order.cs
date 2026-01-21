using web2351_22300713.AppData;

namespace web2351_22300713.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string UserID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }          // Pending / Shipped / Completed / Canceled
        public string PaymentMethod { get; set; }

    
        // Thông tin giao hàng
        public string ReceiverName { get; set; }
        public string ShippingAddress { get; set; }
        public string PhoneNumber { get; set; }

        // Navigation
        public AppUser User { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
