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
            var count = await _context.Countries.CountAsync();
            DatabaseStatus = $"Tabela Countries encontrada. Total de países: {count}.";
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            DatabaseStatus = "Não foi possível consultar Countries. Execute Update-Database e verifique a conexão.";
        }
    }
}
