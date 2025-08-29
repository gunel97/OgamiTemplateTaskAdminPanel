using OganiAdminPanelTask.DataContext.Entities;

namespace OganiAdminPanelTask.Models
{
    public class HomeViewModel
    {
        public List<Product> Products { get; set; } = [];
        public List<Category> Categories { get; set; } = [];

    }
}
