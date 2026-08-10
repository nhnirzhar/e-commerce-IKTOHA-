using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace IKTOHA.Web.ViewModels
{
    public class ProductCreateViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public string? ShortDescription { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public int CategoryId { get; set; }

        public IFormFile? ImageFile { get; set; }

        public List<IFormFile>? ImageFiles { get; set; }

        public int StockS { get; set; }
        public int StockM { get; set; }
        public int StockL { get; set; }
        public int StockXL { get; set; }
    }
}