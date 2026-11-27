using Microsoft.EntityFrameworkCore.Migrations;
namespace CityBreaks.Web.Migrations;
public partial class AddPropertyEntity : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(name: "Properties", columns: table => new
        {
            Id = table.Column<int>(type: "INTEGER", nullable: false).Annotation("Sqlite:Autoincrement", true),
            Name = table.Column<string>(type: "TEXT", nullable: false),
            PricePerNight = table.Column<decimal>(type: "TEXT", nullable: false),
            CityId = table.Column<int>(type: "INTEGER", nullable: false)
        }, constraints: table =>
        {
            table.PrimaryKey("PK_Properties", x => x.Id);
            table.ForeignKey("FK_Properties_Cities_CityId", x => x.CityId, "Cities", "Id", onDelete: ReferentialAction.Cascade);
        });
        migrationBuilder.CreateIndex("IX_Properties_CityId", "Properties", "CityId");
    }
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Properties");
}