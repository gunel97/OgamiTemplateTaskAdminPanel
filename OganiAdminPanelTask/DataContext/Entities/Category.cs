namespace OganiAdminPanelTask.DataContext.Entities
{
    public class Category : BaseEntity
    {
        public required string Name { get; set; }
        public required string IconUrl { get; set; }
        public List<Product> Products { get; set; } = [];
    }
}
