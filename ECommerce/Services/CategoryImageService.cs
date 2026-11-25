using ECommerce.Entities;
using ECommerce.DBContext;
using ECommerce.Shared;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class CategoryImageService : ICategoryImageService
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public CategoryImageService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<List<CategoryImage>> GetAllAsync()
        {
            return await _context.CategoryImages
                .OrderByDescending(c => c.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<CategoryImage>> GetByCategoryAsync(string categoryName)
        {
            return await _context.CategoryImages
                .Where(c => c.CategoryName.ToLower() == categoryName.ToLower())
                .OrderByDescending(c => c.CreatedAt)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<CategoryImage> AddAsync(CategoryImage model)
        {
            // Upload image if base64 data is provided
            if (!string.IsNullOrEmpty(model.ImagePath) && model.ImagePath.Contains("base64,"))
            {
                model.ImagePath = await _fileService.UploadFileWithBase64Async(model.ImagePath, model.Extension);
            }

            _context.CategoryImages.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, CategoryImage model)
        {
            var existing = await _context.CategoryImages.FindAsync(id);
            if (existing == null)
                return false;

            existing.CategoryName = model.CategoryName;
            existing.Color = model.Color;

            // Only replace image if new base64 upload is detected
            if (!string.IsNullOrEmpty(model.ImagePath) && model.ImagePath.Contains("base64,"))
            {
                existing.ImagePath = await _fileService.UploadFileWithBase64Async(model.ImagePath, model.Extension);
                existing.Extension = model.Extension;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.CategoryImages.FindAsync(id);
            if (existing == null)
                return false;

            _context.CategoryImages.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
