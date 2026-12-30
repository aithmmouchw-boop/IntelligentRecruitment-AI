using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recrutement.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class EnforceInnoDbRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // WampServer's current MySQL default is MyISAM. Convert the existing
            // tables first; MyISAM silently discards foreign-key declarations.
            foreach (var table in new[]
            {
                "__EFMigrationsHistory",
                "AspNetRoles", "AspNetUsers", "AspNetRoleClaims", "AspNetUserClaims",
                "AspNetUserLogins", "AspNetUserRoles", "AspNetUserTokens", "OffresEmploi",
                "Candidatures", "Entretiens", "Competences", "LieuxReference", "JournauxSysteme"
            })
            {
                migrationBuilder.Sql($"ALTER TABLE `{table}` ENGINE=InnoDB;");
            }

            var foreignKeys = new (string Name, string AddSql)[]
            {
                ("FK_AspNetRoleClaims_AspNetRoles_RoleId", "ALTER TABLE `AspNetRoleClaims` ADD CONSTRAINT `FK_AspNetRoleClaims_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE"),
                ("FK_AspNetUserClaims_AspNetUsers_UserId", "ALTER TABLE `AspNetUserClaims` ADD CONSTRAINT `FK_AspNetUserClaims_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE"),
                ("FK_AspNetUserLogins_AspNetUsers_UserId", "ALTER TABLE `AspNetUserLogins` ADD CONSTRAINT `FK_AspNetUserLogins_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE"),
                ("FK_AspNetUserRoles_AspNetRoles_RoleId", "ALTER TABLE `AspNetUserRoles` ADD CONSTRAINT `FK_AspNetUserRoles_AspNetRoles_RoleId` FOREIGN KEY (`RoleId`) REFERENCES `AspNetRoles` (`Id`) ON DELETE CASCADE"),
                ("FK_AspNetUserRoles_AspNetUsers_UserId", "ALTER TABLE `AspNetUserRoles` ADD CONSTRAINT `FK_AspNetUserRoles_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE"),
                ("FK_AspNetUserTokens_AspNetUsers_UserId", "ALTER TABLE `AspNetUserTokens` ADD CONSTRAINT `FK_AspNetUserTokens_AspNetUsers_UserId` FOREIGN KEY (`UserId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE CASCADE"),
                ("FK_OffresEmploi_AspNetUsers_RecruteurId", "ALTER TABLE `OffresEmploi` ADD CONSTRAINT `FK_OffresEmploi_AspNetUsers_RecruteurId` FOREIGN KEY (`RecruteurId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT"),
                ("FK_Candidatures_AspNetUsers_CandidatId", "ALTER TABLE `Candidatures` ADD CONSTRAINT `FK_Candidatures_AspNetUsers_CandidatId` FOREIGN KEY (`CandidatId`) REFERENCES `AspNetUsers` (`Id`) ON DELETE RESTRICT"),
                ("FK_Candidatures_OffresEmploi_OffreEmploiId", "ALTER TABLE `Candidatures` ADD CONSTRAINT `FK_Candidatures_OffresEmploi_OffreEmploiId` FOREIGN KEY (`OffreEmploiId`) REFERENCES `OffresEmploi` (`Id`) ON DELETE CASCADE"),
                ("FK_Entretiens_Candidatures_CandidatureId", "ALTER TABLE `Entretiens` ADD CONSTRAINT `FK_Entretiens_Candidatures_CandidatureId` FOREIGN KEY (`CandidatureId`) REFERENCES `Candidatures` (`Id`) ON DELETE CASCADE")
            };

            foreach (var (name, addSql) in foreignKeys)
            {
                migrationBuilder.Sql($"SET @recruitment_fk_sql = IF((SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA = DATABASE() AND CONSTRAINT_NAME = '{name}') = 0, '{addSql}', 'DO 0');");
                migrationBuilder.Sql("PREPARE recruitment_fk_statement FROM @recruitment_fk_sql;");
                migrationBuilder.Sql("EXECUTE recruitment_fk_statement;");
                migrationBuilder.Sql("DEALLOCATE PREPARE recruitment_fk_statement;");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE `Entretiens` DROP FOREIGN KEY `FK_Entretiens_Candidatures_CandidatureId`;");
            migrationBuilder.Sql("ALTER TABLE `Candidatures` DROP FOREIGN KEY `FK_Candidatures_OffresEmploi_OffreEmploiId`;");
            migrationBuilder.Sql("ALTER TABLE `Candidatures` DROP FOREIGN KEY `FK_Candidatures_AspNetUsers_CandidatId`;");
            migrationBuilder.Sql("ALTER TABLE `OffresEmploi` DROP FOREIGN KEY `FK_OffresEmploi_AspNetUsers_RecruteurId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUserTokens` DROP FOREIGN KEY `FK_AspNetUserTokens_AspNetUsers_UserId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUserRoles` DROP FOREIGN KEY `FK_AspNetUserRoles_AspNetUsers_UserId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUserRoles` DROP FOREIGN KEY `FK_AspNetUserRoles_AspNetRoles_RoleId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUserLogins` DROP FOREIGN KEY `FK_AspNetUserLogins_AspNetUsers_UserId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetUserClaims` DROP FOREIGN KEY `FK_AspNetUserClaims_AspNetUsers_UserId`;");
            migrationBuilder.Sql("ALTER TABLE `AspNetRoleClaims` DROP FOREIGN KEY `FK_AspNetRoleClaims_AspNetRoles_RoleId`;");
        }
    }
}
