using ECommerce.DBContext;
using ECommerce.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class ColorOptionService : IColorOptionService
    {
        private readonly AppDbContext _context;

        public ColorOptionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ColorOption>> GetAllAsync()
        {
            return await _context.ColorOptions
                .AsNoTracking()
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<ColorOption> AddAsync(string name, string? hexColor = null)
        {
            var normalizedName = NormalizeName(name);
            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ArgumentException("Colour name is required.", nameof(name));

            var lowerName = normalizedName.ToLowerInvariant();
            var existing = await _context.ColorOptions
                .FirstOrDefaultAsync(c => c.Name.ToLower() == lowerName);

            if (existing is not null)
                return existing;

            var nextSortOrder = await _context.ColorOptions.AnyAsync()
                ? await _context.ColorOptions.MaxAsync(c => c.SortOrder) + 1
                : 1;

            var option = new ColorOption
            {
                Name = normalizedName,
                HexColor = NormalizeHex(hexColor) ?? ColorOptionDefaults.HexFor(normalizedName),
                SortOrder = nextSortOrder,
                CreatedAt = DateTime.UtcNow
            };

            _context.ColorOptions.Add(option);
            await _context.SaveChangesAsync();
            return option;
        }

        private static string NormalizeName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "";

            var parts = name.Trim().Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            var joined = string.Join(" ", parts);
            return joined.Length > 100 ? joined[..100].TrimEnd() : joined;
        }

        private static string? NormalizeHex(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return null;

            var value = hex.Trim().TrimStart('#');
            if (value.Length != 6 || !value.All(Uri.IsHexDigit)) return null;

            return "#" + value.ToUpperInvariant();
        }
    }
}
