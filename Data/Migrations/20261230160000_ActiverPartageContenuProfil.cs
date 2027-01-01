using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Recrutement.Web.Data;

#nullable disable

namespace Recrutement.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230160000_ActiverPartageContenuProfil")]
public partial class ActiverPartageContenuProfil : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "ContenuProfilVisible",
            table: "AspNetUsers",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ContenuProfilVisible", table: "AspNetUsers");
    }
}
