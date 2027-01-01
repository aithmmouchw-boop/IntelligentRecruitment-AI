using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Recrutement.Web.Data;

#nullable disable

namespace Recrutement.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261231110000_AjouterNotificationsCandidat")]
public partial class AjouterNotificationsCandidat : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "DerniereConsultationNotifications",
            table: "AspNetUsers",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.Sql("UPDATE `AspNetUsers` SET `DerniereConsultationNotifications` = UTC_TIMESTAMP(6) WHERE `DerniereConsultationNotifications` IS NULL;");

        migrationBuilder.CreateTable(
            name: "NotificationsCandidats",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                DestinataireId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                ActeurId = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                PublicationId = table.Column<int>(type: "int", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                DateCreation = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                EstLue = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NotificationsCandidats", row => row.Id);
                table.ForeignKey("FK_NotificationsCandidats_AspNetUsers_ActeurId", row => row.ActeurId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_NotificationsCandidats_AspNetUsers_DestinataireId", row => row.DestinataireId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_NotificationsCandidats_PublicationsCandidats_PublicationId", row => row.PublicationId, "PublicationsCandidats", "Id", onDelete: ReferentialAction.Cascade);
            }).Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex("IX_NotificationsCandidats_ActeurId", "NotificationsCandidats", "ActeurId");
        migrationBuilder.CreateIndex("IX_NotificationsCandidats_PublicationId", "NotificationsCandidats", "PublicationId");
        migrationBuilder.CreateIndex("IX_NotificationsCandidats_DestinataireId_EstLue_DateCreation", "NotificationsCandidats", new[] { "DestinataireId", "EstLue", "DateCreation" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("NotificationsCandidats");
        migrationBuilder.DropColumn(name: "DerniereConsultationNotifications", table: "AspNetUsers");
    }
}
