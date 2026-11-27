using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
public partial class ConfigureEntities : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(name: "CountryName", table: "Countries", newName: "country_name");
        migrationBuilder.RenameColumn(name: "CountryCode", table: "Countries", newName: "country_code");
        migrationBuilder.RenameColumn(name: "Name", table: "Cities", newName: "city_name");
        migrationBuilder.RenameColumn(name: "Name", table: "Properties", newName: "property_name");
        migrationBuilder.RenameColumn(name: "PricePerNight", table: "Properties", newName: "price_per_night");
        migrationBuilder.AlterColumn<string>(name: "country_name", table: "Countries", type: "TEXT", maxLength: 100, nullable: false, oldClrType: typeof(string), oldType: "TEXT");
        migrationBuilder.AlterColumn<string>(name: "property_name", table: "Properties", type: "TEXT", maxLength: 150, nullable: false, oldClrType: typeof(string), oldType: "TEXT");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(name: "country_name", table: "Countries", type: "TEXT", nullable: false, oldClrType: typeof(string), oldType: "TEXT", oldMaxLength: 100);
        migrationBuilder.AlterColumn<string>(name: "property_name", table: "Properties", type: "TEXT", nullable: false, oldClrType: typeof(string), oldType: "TEXT", oldMaxLength: 150);
        migrationBuilder.RenameColumn(name: "country_name", table: "Countries", newName: "CountryName");
        migrationBuilder.RenameColumn(name: "country_code", table: "Countries", newName: "CountryCode");
        migrationBuilder.RenameColumn(name: "city_name", table: "Cities", newName: "Name");
        migrationBuilder.RenameColumn(name: "property_name", table: "Properties", newName: "Name");
        migrationBuilder.RenameColumn(name: "price_per_night", table: "Properties", newName: "PricePerNight");
    }
}