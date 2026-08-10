using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace IKTOHA.Web.ViewModels
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}