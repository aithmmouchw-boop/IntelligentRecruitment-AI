using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recrutement.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkOffersToReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LieuReferenceId",
                table: "OffresEmploi",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OffresEmploiCompetences",
                columns: table => new
                {
                    OffreEmploiId = table.Column<int>(type: "int", nullable: false),
                    CompetenceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OffresEmploiCompetences", x => new { x.OffreEmploiId, x.CompetenceId });
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Do not rely on the WampServer default engine; MyISAM ignores FKs.
            migrationBuilder.Sql("ALTER TABLE `OffresEmploiCompetences` ENGINE=InnoDB;");

            // Keep old offers and attach them to a known reference city when possible.
            migrationBuilder.Sql("UPDATE `OffresEmploi` o INNER JOIN `LieuxReference` l ON LOWER(TRIM(o.`Lieu`)) = LOWER(TRIM(l.`Ville`)) SET o.`LieuReferenceId` = l.`Id` WHERE o.`LieuReferenceId` IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_OffresEmploi_LieuReferenceId",
                table: "OffresEmploi",
                column: "LieuReferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_OffresEmploiCompetences_CompetenceId",
                table: "OffresEmploiCompetences",
                column: "CompetenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_OffresEmploi_LieuxReference_LieuReferenceId",
                table: "OffresEmploi",
                column: "LieuReferenceId",
                principalTable: "LieuxReference",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OffresEmploiCompetences_Competences_CompetenceId",
                table: "OffresEmploiCompetences",
                column: "CompetenceId",
                principalTable: "Competences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OffresEmploiCompetences_OffresEmploi_OffreEmploiId",
                table: "OffresEmploiCompetences",
                column: "OffreEmploiId",
                principalTable: "OffresEmploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OffresEmploi_LieuxReference_LieuReferenceId",
                table: "OffresEmploi");

            migrationBuilder.DropTable(
                name: "OffresEmploiCompetences");

            migrationBuilder.DropIndex(
                name: "IX_OffresEmploi_LieuReferenceId",
                table: "OffresEmploi");

            migrationBuilder.DropColumn(
                name: "LieuReferenceId",
                table: "OffresEmploi");
        }
    }
}
