using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CityBreaks.Web.Data.Configurations;
public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(e => e.Name).HasColumnName("property_name").HasMaxLength(150);
        builder.Property(e => e.PricePerNight).HasColumnName("price_per_night");
        builder.HasData(
            new { Id = 1, Name = "Toronto Central Hotel", PricePerNight = 150m, CityId = 1 },
            new { Id = 2, Name = "Ottawa Riverside Apartment", PricePerNight = 120m, CityId = 2 },
            new { Id = 3, Name = "São Paulo City Suites", PricePerNight = 90m, CityId = 3 },
            new { Id = 4, Name = "Paris Garden Residence", PricePerNight = 180m, CityId = 4 });
    }
}