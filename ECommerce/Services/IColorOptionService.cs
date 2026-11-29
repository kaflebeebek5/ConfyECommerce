using ECommerce.Entities;

namespace ECommerce.Services
{
    public interface IColorOptionService
    {
        Task<List<ColorOption>> GetAllAsync();
        Task<ColorOption> AddAsync(string name, string? hexColor = null);
    }
}
