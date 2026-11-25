namespace ECommerce.Entities
{
    public class CategoryImage
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = "";
        public string ImagePath { get; set; } = "";
        public string Extension { get; set; } = "";
        public string? Color { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
