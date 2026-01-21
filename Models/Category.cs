namespace web2351_22300713.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }

        // Navigation
        public ICollection<Product> Products { get; set; }
    }
}
