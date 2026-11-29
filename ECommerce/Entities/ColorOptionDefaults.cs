namespace ECommerce.Entities
{
    /// <summary>
    /// Default colour swatches and the colours seeded when the ColorOptions table is first created.
    /// </summary>
    public static class ColorOptionDefaults
    {
        public static readonly (string Name, string Hex)[] Seed =
        {
            ("Black", "#171717"),
            ("White", "#F5F5F5"),
            ("Beige", "#D5C4A1"),
            ("Peach", "#FFCBA4"),
            ("Tan", "#C8A165"),
            ("Mint Green", "#98D8C8"),
            ("Cherry Red", "#D93025"),
            ("Cream", "#FFFDD0"),
            ("Lavender", "#B57EDC")
        };

        public static string HexFor(string? color)
        {
            var name = (color ?? "").Trim().ToLowerInvariant();

            return name switch
            {
                "black" or "jet black" => "#171717",
                "white" or "off white" => "#F5F5F5",
                "beige" or "oatmeal" => "#D5C4A1",
                "peach" => "#FFCBA4",
                "tan" or "camel" => "#C8A165",
                "mint green" or "mint" => "#98D8C8",
                "cherry red" or "red" => "#D93025",
                "cream" or "vanilla" => "#FFFDD0",
                "lavender" or "lilac" => "#B57EDC",
                "navy" or "navy blue" or "midnight blue" => "#082B4C",
                "blue" or "royal blue" => "#28548A",
                "light blue" or "sky blue" => "#87CEEB",
                "brown" or "chocolate" => "#6B4A2E",
                "dark brown" => "#4A2C1D",
                "grey" or "gray" or "slate" => "#8A8272",
                "light grey" or "light gray" => "#D3D3D3",
                "dark grey" or "dark gray" or "charcoal" => "#555555",
                "olive" or "olive green" => "#5C6B3F",
                "forest green" or "dark green" => "#1F6B45",
                "green" or "emerald" => "#2E9E5B",
                "rust" or "terracotta" => "#C1440E",
                "orange" => "#E67E22",
                "coral" => "#FF7F50",
                "yellow" or "mustard" => "#E4B72C",
                "gold" => "#D4AF37",
                "silver" => "#C0C0C0",
                "pink" or "rose" => "#E88BA5",
                "light pink" => "#F4C2C2",
                "hot pink" or "magenta" => "#FF69B4",
                "purple" or "violet" => "#7B4FA3",
                "maroon" or "burgundy" or "wine" => "#800000",
                "nude" or "skin" => "#E3BC9A",
                "stone" or "taupe" => "#928E85",
                _ => "#B08D57"
            };
        }
    }
}
