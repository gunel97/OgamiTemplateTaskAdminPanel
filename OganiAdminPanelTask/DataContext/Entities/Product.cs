namespace OganiAdminPanelTask.DataContext.Entities
{
    public class Product : BaseEntity
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string CoverImageUrl { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int Quantity { get; set; }
        public decimal Weight { get; set; }
        public bool Availability { get; set; }
        public List<ProductImage> ProductImages { get; set; } = [];
    }
}
