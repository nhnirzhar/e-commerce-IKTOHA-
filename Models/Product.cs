using System.ComponentModel.DataAnnotations;

namespace IKTOHA.Web.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? ImageUrl { get; set; }

        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        // NAVIGATION
        public ICollection<ProductImage> Images { get; set; }
            = new List<ProductImage>();

        public ICollection<ProductSizeStock> SizeStocks { get; set; }
            = new List<ProductSizeStock>();
    }
}