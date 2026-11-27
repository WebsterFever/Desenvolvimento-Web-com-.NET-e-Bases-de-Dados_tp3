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
    }
}