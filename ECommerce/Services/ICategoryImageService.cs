using ECommerce.Entities;

namespace ECommerce.Services
{
    public interface ICategoryImageService
    {
        Task<List<CategoryImage>> GetAllAsync();
        Task<List<CategoryImage>> GetByCategoryAsync(string categoryName);
        Task<CategoryImage> AddAsync(CategoryImage model);
        Task<bool> UpdateAsync(int id, CategoryImage model);
        Task<bool> DeleteAsync(int id);
    }
}
