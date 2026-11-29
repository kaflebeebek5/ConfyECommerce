using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.DBContext
{
    public static class DbInitializer
    {
        /// <summary>
        /// Creates the CategoryImages table if it does not exist.
        /// The project does not use EF migrations, so the table is created at startup.
        /// </summary>
        public static async Task EnsureCategoryImagesTableAsync(AppDbContext context)
        {
            const string sql = @"
IF OBJECT_ID(N'dbo.CategoryImages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoryImages (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CategoryImages PRIMARY KEY,
        CategoryName NVARCHAR(200) NOT NULL,
        ImagePath NVARCHAR(1000) NOT NULL,
        Extension NVARCHAR(20) NOT NULL,
        Color NVARCHAR(100) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END";
            await context.Database.ExecuteSqlRawAsync(sql);
        }

        /// <summary>
        /// Creates and seeds the master ColorOptions table used by the product form and shop filters.
        /// Existing colours already assigned to products are added too, so no filter option is lost.
        /// </summary>
        public static async Task EnsureColorOptionsTableAsync(AppDbContext context)
        {
            const string sql = @"
IF OBJECT_ID(N'dbo.ColorOptions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ColorOptions (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ColorOptions PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        HexColor NVARCHAR(20) NOT NULL CONSTRAINT DF_ColorOptions_HexColor DEFAULT ('#B08D57'),
        SortOrder INT NOT NULL CONSTRAINT DF_ColorOptions_SortOrder DEFAULT (0),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ColorOptions_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_ColorOptions_Name UNIQUE (Name)
    );
END";
            await context.Database.ExecuteSqlRawAsync(sql);

            var existingNames = await context.ColorOptions
                .Select(c => c.Name)
                .ToListAsync();

            var knownNames = new HashSet<string>(existingNames, StringComparer.OrdinalIgnoreCase);
            var nextSortOrder = await context.ColorOptions.AnyAsync()
                ? await context.ColorOptions.MaxAsync(c => c.SortOrder) + 1
                : 1;

            var additions = new List<ColorOption>();

            foreach (var seed in ColorOptionDefaults.Seed)
            {
                if (!knownNames.Add(seed.Name)) continue;

                additions.Add(new ColorOption
                {
                    Name = seed.Name,
                    HexColor = seed.Hex,
                    SortOrder = nextSortOrder++,
                    CreatedAt = DateTime.UtcNow
                });
            }

            var productColors = await context.Products
                .Where(p => !string.IsNullOrWhiteSpace(p.Color))
                .Select(p => p.Color)
                .ToListAsync();

            foreach (var csv in productColors)
            {
                if (string.IsNullOrWhiteSpace(csv)) continue;

                var names = csv.Split(',',
                    StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                foreach (var name in names)
                {
                    var normalized = name.Trim();
                    if (string.IsNullOrWhiteSpace(normalized) || !knownNames.Add(normalized)) continue;

                    additions.Add(new ColorOption
                    {
                        Name = normalized,
                        HexColor = ColorOptionDefaults.HexFor(normalized),
                        SortOrder = nextSortOrder++,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            if (additions.Count == 0) return;

            await context.ColorOptions.AddRangeAsync(additions);
            await context.SaveChangesAsync();
        }
    }
}
