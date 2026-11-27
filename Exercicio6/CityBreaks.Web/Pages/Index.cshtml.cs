using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Pages;
public class IndexModel : PageModel
{
    private readonly CityBreaksContext _context;
    public IndexModel(CityBreaksContext context) => _context = context;
    public List<Country> Countries { get; private set; } = new();
    public string DatabaseStatus { get; private set; } = string.Empty;
    public async Task OnGetAsync()
    {
        try
        {
            Countries = await _context.Countries.Include(c => c.Cities).ThenInclude(c => c.Properties).AsNoTracking().OrderBy(c => c.Id).ToListAsync();
            DatabaseStatus = $"Países: {Countries.Count}. Cidades: {Countries.Sum(c => c.Cities.Count)}. Propriedades: {Countries.Sum(c => c.Cities.Sum(city => city.Properties.Count))}.";
        }
        catch (Microsoft.Data.Sqlite.SqliteException) { DatabaseStatus = "Execute Update-Database e verifique a conexão."; }
    }
}