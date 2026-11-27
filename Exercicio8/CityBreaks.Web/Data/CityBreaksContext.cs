using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
namespace CityBreaks.Web.Data;
public class CityBreaksContext : DbContext { public CityBreaksContext(DbContextOptions<CityBreaksContext> options) : base(options) {} public DbSet<Country> Countries { get; set; } = null!; public DbSet<City> Cities { get; set; } = null!;  public DbSet<Property> Properties { get; set; } = null!;  protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new Configurations.CountryConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.CityConfiguration());
        modelBuilder.ApplyConfiguration(new Configurations.PropertyConfiguration());
    }
}