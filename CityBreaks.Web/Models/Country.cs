namespace CityBreaks.Web.Models;

// Modelo mínimo para que o DbSet<Country> compile no Exercício 1.
public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
