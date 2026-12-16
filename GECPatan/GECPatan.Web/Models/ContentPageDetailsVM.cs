namespace GECPatan.Web.Models.ViewModels
{
    public class ContentPageImageVM
    {
        public string ImageUrl { get; set; } = string.Empty;
        public string? Caption { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class ContentPageDetailsVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? TitleImageUrl { get; set; }
        public string? HtmlContent { get; set; }

        // Fully-resolved (API host prefixed) image URLs, in DisplayOrder
        public List<ContentPageImageVM> Images { get; set; } = new();
        public bool HasTitleImage => !string.IsNullOrWhiteSpace(TitleImageUrl);
        public List<DynamicSectionViewModel> DynamicSections { get; set; } = new();

        public bool HasImages => Images.Any();
    }
}
