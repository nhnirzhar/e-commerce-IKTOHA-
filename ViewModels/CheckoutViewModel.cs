using System.ComponentModel.DataAnnotations;

namespace IKTOHA.Web.ViewModels
{
    public class CheckoutViewModel
    {
        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public string Phone { get; set; } = "";

        public string Email { get; set; } = "";

        [Required]
        public string District { get; set; } = "";

        [Required]
        public string Address { get; set; } = "";
    }
}