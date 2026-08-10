using System.ComponentModel.DataAnnotations;

namespace IKTOHA.Web.ViewModels
{
    public class TrackOrderViewModel
    {
        [Required]
        public string Phone { get; set; } = "";
    }
}