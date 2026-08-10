using System.ComponentModel.DataAnnotations.Schema;

namespace IKTOHA.Web.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string? ImageUrl { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        public ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}