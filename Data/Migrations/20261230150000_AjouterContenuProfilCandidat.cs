using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Recrutement.Web.Data;

#nullable disable

namespace Recrutement.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261230150000_AjouterContenuProfilCandidat")]
public partial class AjouterContenuProfilCandidat : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PublicationsCandidats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CandidatId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Contenu = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                DatePublication = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PublicationsCandidats", row => row.Id);
                table.ForeignKey("FK_PublicationsCandidats_AspNetUsers_CandidatId", row => row.CandidatId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CompetencesProfil",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CandidatId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Nom = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                Niveau = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CompetencesProfil", row => row.Id);
                table.ForeignKey("FK_CompetencesProfil_AspNetUsers_CandidatId", row => row.CandidatId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ExperiencesProfessionnelles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CandidatId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Poste = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                Entreprise = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                Lieu = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Description = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false),
                DateDebut = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DateFin = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                PosteActuel = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ExperiencesProfessionnelles", row => row.Id);
                table.ForeignKey("FK_ExperiencesProfessionnelles_AspNetUsers_CandidatId", row => row.CandidatId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "FormationsCandidats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CandidatId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                Etablissement = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                Diplome = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                Domaine = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                DateDebut = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DateFin = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FormationsCandidats", row => row.Id);
                table.ForeignKey("FK_FormationsCandidats_AspNetUsers_CandidatId", row => row.CandidatId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex("IX_PublicationsCandidats_CandidatId_DatePublication", "PublicationsCandidats", new[] { "CandidatId", "DatePublication" });
        migrationBuilder.CreateIndex("IX_CompetencesProfil_CandidatId_Nom", "CompetencesProfil", new[] { "CandidatId", "Nom" }, unique: true);
        migrationBuilder.CreateIndex("IX_ExperiencesProfessionnelles_CandidatId_DateDebut", "ExperiencesProfessionnelles", new[] { "CandidatId", "DateDebut" });
        migrationBuilder.CreateIndex("IX_FormationsCandidats_CandidatId_DateDebut", "FormationsCandidats", new[] { "CandidatId", "DateDebut" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("CompetencesProfil");
        migrationBuilder.DropTable("ExperiencesProfessionnelles");
        migrationBuilder.DropTable("FormationsCandidats");
        migrationBuilder.DropTable("PublicationsCandidats");
    }
}
