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
    }
}
