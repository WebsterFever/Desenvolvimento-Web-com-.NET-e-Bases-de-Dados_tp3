using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Data;

public class CityBreaksContext : DbContext
{
    // Recebe as opções configuradas no Program.cs por injeção de dependência.
    public CityBreaksContext(DbContextOptions<CityBreaksContext> options)
        : base(options)
    {
    }

    // Representa a futura tabela de países no banco de dados.
    public DbSet<Country> Countries { get; set; } = null!;
}
