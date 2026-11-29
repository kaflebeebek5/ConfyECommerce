namespace ECommerce.Entities
{
    public class ColorOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string HexColor { get; set; } = "#B08D57";
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
