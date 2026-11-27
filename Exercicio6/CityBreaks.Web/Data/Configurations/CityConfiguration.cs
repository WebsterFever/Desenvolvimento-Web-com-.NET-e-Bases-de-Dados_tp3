using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CityBreaks.Web.Data.Configurations;
public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(e => e.Name).HasColumnName("city_name");
        builder.HasData(
            new { Id = 1, Name = "Toronto", CountryId = 1 },
            new { Id = 2, Name = "Ottawa", CountryId = 1 },
            new { Id = 3, Name = "São Paulo", CountryId = 2 },
            new { Id = 4, Name = "Paris", CountryId = 3 });
    }
}