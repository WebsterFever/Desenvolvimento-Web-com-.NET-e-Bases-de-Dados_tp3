using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CityBreaks.Web.Pages;
public class IndexModel : PageModel
{
    private readonly ICityService _cityService;
    public IndexModel(ICityService cityService) => _cityService = cityService;
    public List<City> Cities { get; private set; } = new();
    public string DatabaseStatus { get; private set; } = string.Empty;
    public async Task OnGetAsync()
    {
        try
        {
            Cities = await _cityService.GetAllAsync();
            DatabaseStatus = $"Cidades: {Cities.Count}. Propriedades: {Cities.Sum(c => c.Properties.Count)}.";
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            DatabaseStatus = "Execute Update-Database e verifique a conexão.";
        }
    }
}
