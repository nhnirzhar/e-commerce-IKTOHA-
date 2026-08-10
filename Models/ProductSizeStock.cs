namespace IKTOHA.Web.Models
{
    public class ProductSizeStock
    {
        public int Id { get; set; }

        public string Size { get; set; } = "M"; // S, M, L, XL

        public int Stock { get; set; }

        public int ProductId { get; set; }

        public Product? Product { get; set; }
    }
}