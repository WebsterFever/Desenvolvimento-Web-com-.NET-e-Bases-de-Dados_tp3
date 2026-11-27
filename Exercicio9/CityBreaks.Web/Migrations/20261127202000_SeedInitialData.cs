using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
public partial class SeedInitialData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(table: "Countries", columns: new[] { "Id", "country_code", "country_name" }, values: new object[,] {
            { 1, "CA", "Canada" },
            { 2, "BR", "Brasil" },
            { 3, "FR", "França" }
        });
        migrationBuilder.InsertData(table: "Cities", columns: new[] { "Id", "city_name", "CountryId" }, values: new object[,] {
            { 1, "Toronto", 1 },
            { 2, "Ottawa", 1 },
            { 3, "São Paulo", 2 },
            { 4, "Paris", 3 }
        });
        migrationBuilder.InsertData(table: "Properties", columns: new[] { "Id", "property_name", "price_per_night", "CityId" }, values: new object[,] {
            { 1, "Toronto Central Hotel", "150.0", 1 },
            { 2, "Ottawa Riverside Apartment", "120.0", 2 },
            { 3, "São Paulo City Suites", "90.0", 3 },
            { 4, "Paris Garden Residence", "180.0", 4 }
        });
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(table: "Properties", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Properties", keyColumn: "Id", keyValue: 2);
        migrationBuilder.DeleteData(table: "Properties", keyColumn: "Id", keyValue: 3);
        migrationBuilder.DeleteData(table: "Properties", keyColumn: "Id", keyValue: 4);
        migrationBuilder.DeleteData(table: "Cities", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Cities", keyColumn: "Id", keyValue: 2);
        migrationBuilder.DeleteData(table: "Cities", keyColumn: "Id", keyValue: 3);
        migrationBuilder.DeleteData(table: "Cities", keyColumn: "Id", keyValue: 4);
        migrationBuilder.DeleteData(table: "Countries", keyColumn: "Id", keyValue: 1);
        migrationBuilder.DeleteData(table: "Countries", keyColumn: "Id", keyValue: 2);
        migrationBuilder.DeleteData(table: "Countries", keyColumn: "Id", keyValue: 3);
    }
}