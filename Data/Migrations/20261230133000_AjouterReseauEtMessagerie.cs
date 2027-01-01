using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Recrutement.Web.Data;

#nullable disable

namespace Recrutement.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230133000_AjouterReseauEtMessagerie")]
public partial class AjouterReseauEtMessagerie : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DemandesConnexion",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ExpediteurId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                DestinataireId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Statut = table.Column<int>(type: "int", nullable: false),
                DateDemande = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DateReponse = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DemandesConnexion", row => row.Id);
                table.ForeignKey("FK_DemandesConnexion_AspNetUsers_DestinataireId", row => row.DestinataireId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_DemandesConnexion_AspNetUsers_ExpediteurId", row => row.ExpediteurId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "MessagesPrives",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ExpediteurId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                DestinataireId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Contenu = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                DateEnvoi = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                EstLu = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MessagesPrives", row => row.Id);
                table.ForeignKey("FK_MessagesPrives_AspNetUsers_DestinataireId", row => row.DestinataireId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_MessagesPrives_AspNetUsers_ExpediteurId", row => row.ExpediteurId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex("IX_DemandesConnexion_DestinataireId", "DemandesConnexion", "DestinataireId");
        migrationBuilder.CreateIndex("IX_DemandesConnexion_ExpediteurId_DestinataireId", "DemandesConnexion", new[] { "ExpediteurId", "DestinataireId" }, unique: true);
        migrationBuilder.CreateIndex("IX_MessagesPrives_DestinataireId_EstLu", "MessagesPrives", new[] { "DestinataireId", "EstLu" });
        migrationBuilder.CreateIndex("IX_MessagesPrives_ExpediteurId_DestinataireId_DateEnvoi", "MessagesPrives", new[] { "ExpediteurId", "DestinataireId", "DateEnvoi" });
        migrationBuilder.CreateIndex("IX_MessagesPrives_ExpediteurId", "MessagesPrives", "ExpediteurId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "MessagesPrives");
        migrationBuilder.DropTable(name: "DemandesConnexion");
    }
}
