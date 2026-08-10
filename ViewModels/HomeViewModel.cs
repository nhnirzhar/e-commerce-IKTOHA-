using IKTOHA.Web.Models;

namespace IKTOHA.Web.ViewModels
{
    public class HomeViewModel
    {
        public List<Banner> Banners { get; set; }
            = new();

        public List<Category> Categories { get; set; }
            = new();

        public List<Product> NewArrivals { get; set; }
            = new();

        public List<Product> FeaturedProducts { get; set; }
            = new();
    }
}