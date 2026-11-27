using CityBreaks.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CityBreaks.Web.Migrations;

[DbContext(typeof(CityBreaksContext))]
[Migration("20261127184700_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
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
