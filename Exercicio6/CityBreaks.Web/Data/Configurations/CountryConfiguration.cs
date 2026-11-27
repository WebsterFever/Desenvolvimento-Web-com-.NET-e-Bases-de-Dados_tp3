using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CityBreaks.Web.Data.Configurations;
public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(e => e.CountryName).HasColumnName("country_name").HasMaxLength(100);
        builder.Property(e => e.CountryCode).HasColumnName("country_code");
        builder.HasData(
            new { Id = 1, CountryCode = "CA", CountryName = "Canada" },
            new { Id = 2, CountryCode = "BR", CountryName = "Brasil" },
            new { Id = 3, CountryCode = "FR", CountryName = "França" });
    }
}