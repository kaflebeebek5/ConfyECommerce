-- ================================================================
-- CategoryImages table for category thumbnail uploads
-- Database: ECommerceDB
-- This script is safe to re-run (creates the table only if missing).
-- ================================================================

IF OBJECT_ID(N'dbo.CategoryImages', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoryImages (
        Id           INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_CategoryImages PRIMARY KEY,
        CategoryName NVARCHAR(200)  NOT NULL,
        ImagePath    NVARCHAR(1000) NOT NULL,
        Extension    NVARCHAR(20)   NOT NULL,
        Color        NVARCHAR(100)  NULL,
        CreatedAt    DATETIME2      NOT NULL
            CONSTRAINT DF_CategoryImages_CreatedAt DEFAULT (SYSUTCDATETIME())
    );
END;
GO

-- Optional: index for faster lookups by category
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'IX_CategoryImages_CategoryName'
      AND object_id = OBJECT_ID(N'dbo.CategoryImages')
)
BEGIN
    CREATE INDEX IX_CategoryImages_CategoryName
        ON dbo.CategoryImages (CategoryName);
END;
GO
