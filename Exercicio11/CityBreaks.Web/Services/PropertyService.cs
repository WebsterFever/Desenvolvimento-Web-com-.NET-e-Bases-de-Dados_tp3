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
}