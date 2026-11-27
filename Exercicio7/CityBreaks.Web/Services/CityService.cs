using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Services;
public class CityService : ICityService
{
    private readonly CityBreaksContext _context;
    public CityService(CityBreaksContext context) => _context = context;

    // Carrega as cidades e seus relacionamentos em uma consulta.
    public async Task<List<City>> GetAllAsync()
    {
        return await _context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties)
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }
}
