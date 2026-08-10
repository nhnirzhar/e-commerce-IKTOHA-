namespace IKTOHA.Web.Models
{
    public class Banner
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string? Subtitle { get; set; }

        public string ImageUrl { get; set; } = "";

        public string ButtonText { get; set; } = "Shop Now";

        public string ButtonLink { get; set; } = "/Product";

        public bool IsActive { get; set; } = true;
    }
}