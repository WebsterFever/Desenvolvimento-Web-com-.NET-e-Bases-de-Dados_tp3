using CityBreaks.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace CityBreaks.Web.Migrations;

[DbContext(typeof(CityBreaksContext))]
partial class CityBreaksContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.11");
        modelBuilder.Entity("CityBreaks.Web.Models.Country", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER");
            b.Property<string>("CountryCode").IsRequired().HasColumnType("TEXT");
            b.Property<string>("CountryName").IsRequired().HasColumnType("TEXT");
            b.HasKey("Id");
            b.ToTable("Countries");
        });
    }
}
