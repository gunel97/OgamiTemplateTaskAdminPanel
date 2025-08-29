using Microsoft.AspNetCore.Mvc.Rendering;
using OganiAdminPanelTask.DataContext.Entities;

namespace OganiAdminPanelTask.Areas.Admin.Models
{
    public class ProductCreateViewModel
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile CoverImageFile { get; set; }=null!;
        public IFormFile[] ImageFiles { get; set; } = null!;
        public decimal Price {  get; set; }
        public int CategoryId { get; set; }
        public List<SelectListItem> CategorySelectListItems { get; set; } = [];
    }

    public class ProductUpdateViewModel
    {
        public string Name { get; set; }=null!;
        public string Description { get; set; } = null!;
        public string CoverImageUrl { get; set; } = null!;
        public IFormFile? CoverImageFile { get; set; }
        public List<ProductImage> Images { get; set; } = [];
        public IFormFile[]? ImageFiles { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public List<SelectListItem> CategorySelectListItems { get; set; } = [];
    }
}
