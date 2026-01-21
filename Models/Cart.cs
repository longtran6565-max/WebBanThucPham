using web2351_22300713.AppData;

namespace web2351_22300713.Models
{
    public class Cart
    {
        public int CartID { get; set; }
        public string UserID { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation
        public AppUser User { get; set; }
        public ICollection<CartItem> CartItems { get; set; }
    }
}
