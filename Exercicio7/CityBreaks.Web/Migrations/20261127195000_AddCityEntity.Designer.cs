using CityBreaks.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
[DbContext(typeof(CityBreaksContext))]
[Migration("20261127195000_AddCityEntity")] partial class AddCityEntity { protected override void BuildTargetModel(ModelBuilder modelBuilder) { modelBuilder.HasAnnotation("ProductVersion","8.0.11");
modelBuilder.Entity("CityBreaks.Web.Models.Country", b => { b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER"); b.Property<string>("CountryCode").IsRequired().HasColumnType("TEXT"); b.Property<string>("CountryName").IsRequired().HasColumnType("TEXT"); b.HasKey("Id"); b.ToTable("Countries"); });
modelBuilder.Entity("CityBreaks.Web.Models.City", b => { b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("INTEGER"); b.Property<string>("Name").IsRequired().HasColumnType("TEXT"); b.Property<int>("CountryId").HasColumnType("INTEGER"); b.HasKey("Id"); b.HasIndex("CountryId"); b.ToTable("Cities"); });
modelBuilder.Entity("CityBreaks.Web.Models.City", b => { b.HasOne("CityBreaks.Web.Models.Country","Country").WithMany("Cities").HasForeignKey("CountryId").OnDelete(DeleteBehavior.Cascade).IsRequired(); b.Navigation("Country"); });
modelBuilder.Entity("CityBreaks.Web.Models.Country", b => b.Navigation("Cities")); } }