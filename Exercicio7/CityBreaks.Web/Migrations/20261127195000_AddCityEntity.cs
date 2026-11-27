using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
public partial class AddCityEntity : Migration {
protected override void Up(MigrationBuilder migrationBuilder) {
migrationBuilder.CreateTable(name:"Cities", columns: table => new { Id=table.Column<int>(type:"INTEGER",nullable:false).Annotation("Sqlite:Autoincrement",true), Name=table.Column<string>(type:"TEXT",nullable:false), CountryId=table.Column<int>(type:"INTEGER",nullable:false) }, constraints: table => { table.PrimaryKey("PK_Cities",x=>x.Id); table.ForeignKey("FK_Cities_Countries_CountryId",x=>x.CountryId,"Countries","Id",onDelete:ReferentialAction.Cascade); });
migrationBuilder.CreateIndex("IX_Cities_CountryId","Cities","CountryId"); }
protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Cities"); }