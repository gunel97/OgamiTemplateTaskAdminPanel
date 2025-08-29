namespace OganiAdminPanelTask.Areas.Admin.Models
{
    public class CategoryCreateViewModel
    {
        public required string Name {  get; set; }
        public IFormFile ImageFile { get; set; } = null!;
    }

    public class CategoryUpdateViewModel
    {
        public required string Name { get; set; }
        public string? ImageUrl { get; set; }
        public IFormFile? ImageFile { get; set; }
    }
}
