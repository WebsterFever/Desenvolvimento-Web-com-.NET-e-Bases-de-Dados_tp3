using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
public partial class AddSoftDelete : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Properties", type: "TEXT", nullable: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "DeletedAt", table: "Properties");
    }
}