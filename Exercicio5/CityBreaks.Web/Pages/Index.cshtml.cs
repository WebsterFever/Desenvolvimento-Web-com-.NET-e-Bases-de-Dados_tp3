using CityBreaks.Web.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Pages;
public class IndexModel : PageModel
{
    private readonly CityBreaksContext _context;
    public IndexModel(CityBreaksContext context) => _context = context;
    public string DatabaseStatus { get; private set; } = string.Empty;
    public async Task OnGetAsync()
    {
        try
        {
            var countries = await _context.Countries.CountAsync();
            var cities = await _context.Cities.CountAsync();
            var properties = await _context.Properties.Include(p => p.City).ToListAsync();
            DatabaseStatus = $"Tabelas Countries, Cities e Properties encontradas. Países: {countries}. Cidades: {cities}. Propriedades: {properties.Count}.";
        }
        catch (Microsoft.Data.Sqlite.SqliteException) { DatabaseStatus = "Execute Update-Database e verifique a conexão."; }
    }
}