using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Recrutement.Web.Data;

#nullable disable

namespace Recrutement.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230120000_AjouterVisibiliteProfilCandidat")]
public partial class AjouterVisibiliteProfilCandidat : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AccrocheProfil",
            table: "AspNetUsers",
            type: "varchar(160)",
            maxLength: 160,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "ProfilVisible",
            table: "AspNetUsers",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "AccrocheProfil", table: "AspNetUsers");
        migrationBuilder.DropColumn(name: "ProfilVisible", table: "AspNetUsers");
    }
}
