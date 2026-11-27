using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using CityBreaks.Web.Data;
namespace CityBreaks.Web.Services;
public class PropertyService : IPropertyService
{
    private readonly CityBreaksContext _context;
    public PropertyService(CityBreaksContext context) => _context = context;
    public async Task<bool> DeleteAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null || property.DeletedAt != null) return false;
        property.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName)
    {
        IQueryable<Property> query = _context.Properties.AsNoTracking()
            .Include(p => p.City).ThenInclude(c => c.Country)
            .Where(p => p.DeletedAt == null);
        // SQLite EF Core 8 não suporta comparações relacionais de decimal diretamente.
        // Converte para double na consulta SQL, adequado aos preços deste exercício.
        if (minPrice.HasValue)
            query = query.Where(p => (double)p.PricePerNight >= (double)minPrice.Value);
        if (maxPrice.HasValue)
            query = query.Where(p => (double)p.PricePerNight <= (double)maxPrice.Value);
        if (!string.IsNullOrWhiteSpace(cityName))
            query = query.Where(p => EF.Functions.Collate(p.City.Name, "NOCASE") == cityName.Trim());
        if (!string.IsNullOrWhiteSpace(propertyName))
        {
            var term = propertyName.Trim().ToLowerInvariant();
            query = query.Where(p => p.Name.ToLower().Contains(term));
        }
        return await query.OrderBy(p => p.Id).ToListAsync();
    }
}