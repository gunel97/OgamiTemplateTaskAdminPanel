using OganiAdminPanelTask.DataContext.Entities;

namespace OganiAdminPanelTask.Models
{
    public class ShopViewModel
    {
        public List<Product> Products { get; set; } = [];
        public List<Category> Categories { get; set; } = [];
    }
}
