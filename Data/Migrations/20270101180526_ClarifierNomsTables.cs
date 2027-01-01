using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recrutement.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class ClarifierNomsTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_Candidatures_AspNetUsers_CandidatId",
                table: "Candidatures");

            migrationBuilder.DropForeignKey(
                name: "FK_Candidatures_OffresEmploi_OffreEmploiId",
                table: "Candidatures");

            migrationBuilder.DropForeignKey(
                name: "FK_CompetencesProfil_AspNetUsers_CandidatId",
                table: "CompetencesProfil");

            migrationBuilder.DropForeignKey(
                name: "FK_DemandesConnexion_AspNetUsers_DestinataireId",
                table: "DemandesConnexion");

            migrationBuilder.DropForeignKey(
                name: "FK_DemandesConnexion_AspNetUsers_ExpediteurId",
                table: "DemandesConnexion");

            migrationBuilder.DropForeignKey(
                name: "FK_Entretiens_Candidatures_CandidatureId",
                table: "Entretiens");

            migrationBuilder.DropForeignKey(
                name: "FK_ExperiencesProfessionnelles_AspNetUsers_CandidatId",
                table: "ExperiencesProfessionnelles");

            migrationBuilder.DropForeignKey(
                name: "FK_FormationsCandidats_AspNetUsers_CandidatId",
                table: "FormationsCandidats");

            migrationBuilder.DropForeignKey(
                name: "FK_MessagesPrives_AspNetUsers_DestinataireId",
                table: "MessagesPrives");

            migrationBuilder.DropForeignKey(
                name: "FK_MessagesPrives_AspNetUsers_ExpediteurId",
                table: "MessagesPrives");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationsCandidats_AspNetUsers_ActeurId",
                table: "NotificationsCandidats");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationsCandidats_AspNetUsers_DestinataireId",
                table: "NotificationsCandidats");

            migrationBuilder.DropForeignKey(
                name: "FK_NotificationsCandidats_PublicationsCandidats_PublicationId",
                table: "NotificationsCandidats");

            migrationBuilder.DropForeignKey(
                name: "FK_OffresEmploi_AspNetUsers_RecruteurId",
                table: "OffresEmploi");

            migrationBuilder.DropForeignKey(
                name: "FK_OffresEmploi_LieuxReference_LieuReferenceId",
                table: "OffresEmploi");

            migrationBuilder.DropForeignKey(
                name: "FK_OffresEmploiCompetences_Competences_CompetenceId",
                table: "OffresEmploiCompetences");

            migrationBuilder.DropForeignKey(
                name: "FK_OffresEmploiCompetences_OffresEmploi_OffreEmploiId",
                table: "OffresEmploiCompetences");

            migrationBuilder.DropForeignKey(
                name: "FK_PublicationsCandidats_AspNetUsers_CandidatId",
                table: "PublicationsCandidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Entretiens",
                table: "Entretiens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Competences",
                table: "Competences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Candidatures",
                table: "Candidatures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PublicationsCandidats",
                table: "PublicationsCandidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OffresEmploiCompetences",
                table: "OffresEmploiCompetences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OffresEmploi",
                table: "OffresEmploi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NotificationsCandidats",
                table: "NotificationsCandidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MessagesPrives",
                table: "MessagesPrives");

            migrationBuilder.DropIndex(
                name: "IX_MessagesPrives_ExpediteurId",
                table: "MessagesPrives");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LieuxReference",
                table: "LieuxReference");

            migrationBuilder.DropPrimaryKey(
                name: "PK_JournauxSysteme",
                table: "JournauxSysteme");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FormationsCandidats",
                table: "FormationsCandidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExperiencesProfessionnelles",
                table: "ExperiencesProfessionnelles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DemandesConnexion",
                table: "DemandesConnexion");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompetencesProfil",
                table: "CompetencesProfil");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "Entretiens",
                newName: "entretiens");

            migrationBuilder.RenameTable(
                name: "Competences",
                newName: "competences");

            migrationBuilder.RenameTable(
                name: "Candidatures",
                newName: "candidatures");

            migrationBuilder.RenameTable(
                name: "PublicationsCandidats",
                newName: "publications_candidats");

            migrationBuilder.RenameTable(
                name: "OffresEmploiCompetences",
                newName: "offres_emploi_competences");

            migrationBuilder.RenameTable(
                name: "OffresEmploi",
                newName: "offres_emploi");

            migrationBuilder.RenameTable(
                name: "NotificationsCandidats",
                newName: "notifications_candidats");

            migrationBuilder.RenameTable(
                name: "MessagesPrives",
                newName: "messages_prives");

            migrationBuilder.RenameTable(
                name: "LieuxReference",
                newName: "lieux_reference");

            migrationBuilder.RenameTable(
                name: "JournauxSysteme",
                newName: "journaux_systeme");

            migrationBuilder.RenameTable(
                name: "FormationsCandidats",
                newName: "formations_candidats");

            migrationBuilder.RenameTable(
                name: "ExperiencesProfessionnelles",
                newName: "experiences_professionnelles");

            migrationBuilder.RenameTable(
                name: "DemandesConnexion",
                newName: "demandes_connexion");

            migrationBuilder.RenameTable(
                name: "CompetencesProfil",
                newName: "competences_profil");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "utilisateurs_jetons");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "utilisateurs");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "utilisateurs_roles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "utilisateurs_connexions");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "utilisateurs_revendications");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "roles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "roles_revendications");

            migrationBuilder.RenameIndex(
                name: "IX_Entretiens_CandidatureId",
                table: "entretiens",
                newName: "IX_entretiens_CandidatureId");

            migrationBuilder.RenameIndex(
                name: "IX_Competences_Nom",
                table: "competences",
                newName: "IX_competences_Nom");

            migrationBuilder.RenameIndex(
                name: "IX_Candidatures_OffreEmploiId_CandidatId",
                table: "candidatures",
                newName: "IX_candidatures_OffreEmploiId_CandidatId");

            migrationBuilder.RenameIndex(
                name: "IX_Candidatures_CandidatId",
                table: "candidatures",
                newName: "IX_candidatures_CandidatId");

            migrationBuilder.RenameIndex(
                name: "IX_PublicationsCandidats_CandidatId_DatePublication",
                table: "publications_candidats",
                newName: "IX_publications_candidats_CandidatId_DatePublication");

            migrationBuilder.RenameIndex(
                name: "IX_OffresEmploiCompetences_CompetenceId",
                table: "offres_emploi_competences",
                newName: "IX_offres_emploi_competences_CompetenceId");

            migrationBuilder.RenameIndex(
                name: "IX_OffresEmploi_RecruteurId",
                table: "offres_emploi",
                newName: "IX_offres_emploi_RecruteurId");

            migrationBuilder.RenameIndex(
                name: "IX_OffresEmploi_LieuReferenceId",
                table: "offres_emploi",
                newName: "IX_offres_emploi_LieuReferenceId");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationsCandidats_PublicationId",
                table: "notifications_candidats",
                newName: "IX_notifications_candidats_PublicationId");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationsCandidats_DestinataireId_EstLue_DateCreation",
                table: "notifications_candidats",
                newName: "IX_notifications_candidats_DestinataireId_EstLue_DateCreation");

            migrationBuilder.RenameIndex(
                name: "IX_NotificationsCandidats_ActeurId",
                table: "notifications_candidats",
                newName: "IX_notifications_candidats_ActeurId");

            migrationBuilder.RenameIndex(
                name: "IX_MessagesPrives_ExpediteurId_DestinataireId_DateEnvoi",
                table: "messages_prives",
                newName: "IX_messages_prives_ExpediteurId_DestinataireId_DateEnvoi");

            migrationBuilder.RenameIndex(
                name: "IX_MessagesPrives_DestinataireId_EstLu",
                table: "messages_prives",
                newName: "IX_messages_prives_DestinataireId_EstLu");

            migrationBuilder.RenameIndex(
                name: "IX_LieuxReference_Ville",
                table: "lieux_reference",
                newName: "IX_lieux_reference_Ville");

            migrationBuilder.RenameIndex(
                name: "IX_FormationsCandidats_CandidatId_DateDebut",
                table: "formations_candidats",
                newName: "IX_formations_candidats_CandidatId_DateDebut");

            migrationBuilder.RenameIndex(
                name: "IX_ExperiencesProfessionnelles_CandidatId_DateDebut",
                table: "experiences_professionnelles",
                newName: "IX_experiences_professionnelles_CandidatId_DateDebut");

            migrationBuilder.RenameIndex(
                name: "IX_DemandesConnexion_ExpediteurId_DestinataireId",
                table: "demandes_connexion",
                newName: "IX_demandes_connexion_ExpediteurId_DestinataireId");

            migrationBuilder.RenameIndex(
                name: "IX_DemandesConnexion_DestinataireId",
                table: "demandes_connexion",
                newName: "IX_demandes_connexion_DestinataireId");

            migrationBuilder.RenameIndex(
                name: "IX_CompetencesProfil_CandidatId_Nom",
                table: "competences_profil",
                newName: "IX_competences_profil_CandidatId_Nom");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "utilisateurs_roles",
                newName: "IX_utilisateurs_roles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "utilisateurs_connexions",
                newName: "IX_utilisateurs_connexions_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "utilisateurs_revendications",
                newName: "IX_utilisateurs_revendications_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "roles_revendications",
                newName: "IX_roles_revendications_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_entretiens",
                table: "entretiens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_competences",
                table: "competences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_candidatures",
                table: "candidatures",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_publications_candidats",
                table: "publications_candidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_offres_emploi_competences",
                table: "offres_emploi_competences",
                columns: new[] { "OffreEmploiId", "CompetenceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_offres_emploi",
                table: "offres_emploi",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_notifications_candidats",
                table: "notifications_candidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_messages_prives",
                table: "messages_prives",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_lieux_reference",
                table: "lieux_reference",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_journaux_systeme",
                table: "journaux_systeme",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_formations_candidats",
                table: "formations_candidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_experiences_professionnelles",
                table: "experiences_professionnelles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_demandes_connexion",
                table: "demandes_connexion",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_competences_profil",
                table: "competences_profil",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs_jetons",
                table: "utilisateurs_jetons",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs_roles",
                table: "utilisateurs_roles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs_connexions",
                table: "utilisateurs_connexions",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs_revendications",
                table: "utilisateurs_revendications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_roles",
                table: "roles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_roles_revendications",
                table: "roles_revendications",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_candidatures_offres_emploi_OffreEmploiId",
                table: "candidatures",
                column: "OffreEmploiId",
                principalTable: "offres_emploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_candidatures_utilisateurs_CandidatId",
                table: "candidatures",
                column: "CandidatId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_competences_profil_utilisateurs_CandidatId",
                table: "competences_profil",
                column: "CandidatId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_demandes_connexion_utilisateurs_DestinataireId",
                table: "demandes_connexion",
                column: "DestinataireId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_demandes_connexion_utilisateurs_ExpediteurId",
                table: "demandes_connexion",
                column: "ExpediteurId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_entretiens_candidatures_CandidatureId",
                table: "entretiens",
                column: "CandidatureId",
                principalTable: "candidatures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_experiences_professionnelles_utilisateurs_CandidatId",
                table: "experiences_professionnelles",
                column: "CandidatId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_formations_candidats_utilisateurs_CandidatId",
                table: "formations_candidats",
                column: "CandidatId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_messages_prives_utilisateurs_DestinataireId",
                table: "messages_prives",
                column: "DestinataireId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_messages_prives_utilisateurs_ExpediteurId",
                table: "messages_prives",
                column: "ExpediteurId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_notifications_candidats_publications_candidats_PublicationId",
                table: "notifications_candidats",
                column: "PublicationId",
                principalTable: "publications_candidats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_notifications_candidats_utilisateurs_ActeurId",
                table: "notifications_candidats",
                column: "ActeurId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_notifications_candidats_utilisateurs_DestinataireId",
                table: "notifications_candidats",
                column: "DestinataireId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_offres_emploi_lieux_reference_LieuReferenceId",
                table: "offres_emploi",
                column: "LieuReferenceId",
                principalTable: "lieux_reference",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_offres_emploi_utilisateurs_RecruteurId",
                table: "offres_emploi",
                column: "RecruteurId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_offres_emploi_competences_competences_CompetenceId",
                table: "offres_emploi_competences",
                column: "CompetenceId",
                principalTable: "competences",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_offres_emploi_competences_offres_emploi_OffreEmploiId",
                table: "offres_emploi_competences",
                column: "OffreEmploiId",
                principalTable: "offres_emploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_publications_candidats_utilisateurs_CandidatId",
                table: "publications_candidats",
                column: "CandidatId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_roles_revendications_roles_RoleId",
                table: "roles_revendications",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_utilisateurs_connexions_utilisateurs_UserId",
                table: "utilisateurs_connexions",
                column: "UserId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_utilisateurs_jetons_utilisateurs_UserId",
                table: "utilisateurs_jetons",
                column: "UserId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_utilisateurs_revendications_utilisateurs_UserId",
                table: "utilisateurs_revendications",
                column: "UserId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_utilisateurs_roles_roles_RoleId",
                table: "utilisateurs_roles",
                column: "RoleId",
                principalTable: "roles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_utilisateurs_roles_utilisateurs_UserId",
                table: "utilisateurs_roles",
                column: "UserId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_candidatures_offres_emploi_OffreEmploiId",
                table: "candidatures");

            migrationBuilder.DropForeignKey(
                name: "FK_candidatures_utilisateurs_CandidatId",
                table: "candidatures");

            migrationBuilder.DropForeignKey(
                name: "FK_competences_profil_utilisateurs_CandidatId",
                table: "competences_profil");

            migrationBuilder.DropForeignKey(
                name: "FK_demandes_connexion_utilisateurs_DestinataireId",
                table: "demandes_connexion");

            migrationBuilder.DropForeignKey(
                name: "FK_demandes_connexion_utilisateurs_ExpediteurId",
                table: "demandes_connexion");

            migrationBuilder.DropForeignKey(
                name: "FK_entretiens_candidatures_CandidatureId",
                table: "entretiens");

            migrationBuilder.DropForeignKey(
                name: "FK_experiences_professionnelles_utilisateurs_CandidatId",
                table: "experiences_professionnelles");

            migrationBuilder.DropForeignKey(
                name: "FK_formations_candidats_utilisateurs_CandidatId",
                table: "formations_candidats");

            migrationBuilder.DropForeignKey(
                name: "FK_messages_prives_utilisateurs_DestinataireId",
                table: "messages_prives");

            migrationBuilder.DropForeignKey(
                name: "FK_messages_prives_utilisateurs_ExpediteurId",
                table: "messages_prives");

            migrationBuilder.DropForeignKey(
                name: "FK_notifications_candidats_publications_candidats_PublicationId",
                table: "notifications_candidats");

            migrationBuilder.DropForeignKey(
                name: "FK_notifications_candidats_utilisateurs_ActeurId",
                table: "notifications_candidats");

            migrationBuilder.DropForeignKey(
                name: "FK_notifications_candidats_utilisateurs_DestinataireId",
                table: "notifications_candidats");

            migrationBuilder.DropForeignKey(
                name: "FK_offres_emploi_lieux_reference_LieuReferenceId",
                table: "offres_emploi");

            migrationBuilder.DropForeignKey(
                name: "FK_offres_emploi_utilisateurs_RecruteurId",
                table: "offres_emploi");

            migrationBuilder.DropForeignKey(
                name: "FK_offres_emploi_competences_competences_CompetenceId",
                table: "offres_emploi_competences");

            migrationBuilder.DropForeignKey(
                name: "FK_offres_emploi_competences_offres_emploi_OffreEmploiId",
                table: "offres_emploi_competences");

            migrationBuilder.DropForeignKey(
                name: "FK_publications_candidats_utilisateurs_CandidatId",
                table: "publications_candidats");

            migrationBuilder.DropForeignKey(
                name: "FK_roles_revendications_roles_RoleId",
                table: "roles_revendications");

            migrationBuilder.DropForeignKey(
                name: "FK_utilisateurs_connexions_utilisateurs_UserId",
                table: "utilisateurs_connexions");

            migrationBuilder.DropForeignKey(
                name: "FK_utilisateurs_jetons_utilisateurs_UserId",
                table: "utilisateurs_jetons");

            migrationBuilder.DropForeignKey(
                name: "FK_utilisateurs_revendications_utilisateurs_UserId",
                table: "utilisateurs_revendications");

            migrationBuilder.DropForeignKey(
                name: "FK_utilisateurs_roles_roles_RoleId",
                table: "utilisateurs_roles");

            migrationBuilder.DropForeignKey(
                name: "FK_utilisateurs_roles_utilisateurs_UserId",
                table: "utilisateurs_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_entretiens",
                table: "entretiens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_competences",
                table: "competences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_candidatures",
                table: "candidatures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs_roles",
                table: "utilisateurs_roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs_revendications",
                table: "utilisateurs_revendications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs_jetons",
                table: "utilisateurs_jetons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs_connexions",
                table: "utilisateurs_connexions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_roles_revendications",
                table: "roles_revendications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_roles",
                table: "roles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_publications_candidats",
                table: "publications_candidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_offres_emploi_competences",
                table: "offres_emploi_competences");

            migrationBuilder.DropPrimaryKey(
                name: "PK_offres_emploi",
                table: "offres_emploi");

            migrationBuilder.DropPrimaryKey(
                name: "PK_notifications_candidats",
                table: "notifications_candidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_messages_prives",
                table: "messages_prives");

            migrationBuilder.DropPrimaryKey(
                name: "PK_lieux_reference",
                table: "lieux_reference");

            migrationBuilder.DropPrimaryKey(
                name: "PK_journaux_systeme",
                table: "journaux_systeme");

            migrationBuilder.DropPrimaryKey(
                name: "PK_formations_candidats",
                table: "formations_candidats");

            migrationBuilder.DropPrimaryKey(
                name: "PK_experiences_professionnelles",
                table: "experiences_professionnelles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_demandes_connexion",
                table: "demandes_connexion");

            migrationBuilder.DropPrimaryKey(
                name: "PK_competences_profil",
                table: "competences_profil");

            migrationBuilder.RenameTable(
                name: "entretiens",
                newName: "Entretiens");

            migrationBuilder.RenameTable(
                name: "competences",
                newName: "Competences");

            migrationBuilder.RenameTable(
                name: "candidatures",
                newName: "Candidatures");

            migrationBuilder.RenameTable(
                name: "utilisateurs_roles",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "utilisateurs_revendications",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "utilisateurs_jetons",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "utilisateurs_connexions",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "utilisateurs",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "roles_revendications",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "roles",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "publications_candidats",
                newName: "PublicationsCandidats");

            migrationBuilder.RenameTable(
                name: "offres_emploi_competences",
                newName: "OffresEmploiCompetences");

            migrationBuilder.RenameTable(
                name: "offres_emploi",
                newName: "OffresEmploi");

            migrationBuilder.RenameTable(
                name: "notifications_candidats",
                newName: "NotificationsCandidats");

            migrationBuilder.RenameTable(
                name: "messages_prives",
                newName: "MessagesPrives");

            migrationBuilder.RenameTable(
                name: "lieux_reference",
                newName: "LieuxReference");

            migrationBuilder.RenameTable(
                name: "journaux_systeme",
                newName: "JournauxSysteme");

            migrationBuilder.RenameTable(
                name: "formations_candidats",
                newName: "FormationsCandidats");

            migrationBuilder.RenameTable(
                name: "experiences_professionnelles",
                newName: "ExperiencesProfessionnelles");

            migrationBuilder.RenameTable(
                name: "demandes_connexion",
                newName: "DemandesConnexion");

            migrationBuilder.RenameTable(
                name: "competences_profil",
                newName: "CompetencesProfil");

            migrationBuilder.RenameIndex(
                name: "IX_entretiens_CandidatureId",
                table: "Entretiens",
                newName: "IX_Entretiens_CandidatureId");

            migrationBuilder.RenameIndex(
                name: "IX_competences_Nom",
                table: "Competences",
                newName: "IX_Competences_Nom");

            migrationBuilder.RenameIndex(
                name: "IX_candidatures_OffreEmploiId_CandidatId",
                table: "Candidatures",
                newName: "IX_Candidatures_OffreEmploiId_CandidatId");

            migrationBuilder.RenameIndex(
                name: "IX_candidatures_CandidatId",
                table: "Candidatures",
                newName: "IX_Candidatures_CandidatId");

            migrationBuilder.RenameIndex(
                name: "IX_utilisateurs_roles_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_utilisateurs_revendications_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_utilisateurs_connexions_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_roles_revendications_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_publications_candidats_CandidatId_DatePublication",
                table: "PublicationsCandidats",
                newName: "IX_PublicationsCandidats_CandidatId_DatePublication");

            migrationBuilder.RenameIndex(
                name: "IX_offres_emploi_competences_CompetenceId",
                table: "OffresEmploiCompetences",
                newName: "IX_OffresEmploiCompetences_CompetenceId");

            migrationBuilder.RenameIndex(
                name: "IX_offres_emploi_RecruteurId",
                table: "OffresEmploi",
                newName: "IX_OffresEmploi_RecruteurId");

            migrationBuilder.RenameIndex(
                name: "IX_offres_emploi_LieuReferenceId",
                table: "OffresEmploi",
                newName: "IX_OffresEmploi_LieuReferenceId");

            migrationBuilder.RenameIndex(
                name: "IX_notifications_candidats_PublicationId",
                table: "NotificationsCandidats",
                newName: "IX_NotificationsCandidats_PublicationId");

            migrationBuilder.RenameIndex(
                name: "IX_notifications_candidats_DestinataireId_EstLue_DateCreation",
                table: "NotificationsCandidats",
                newName: "IX_NotificationsCandidats_DestinataireId_EstLue_DateCreation");

            migrationBuilder.RenameIndex(
                name: "IX_notifications_candidats_ActeurId",
                table: "NotificationsCandidats",
                newName: "IX_NotificationsCandidats_ActeurId");

            migrationBuilder.RenameIndex(
                name: "IX_messages_prives_ExpediteurId_DestinataireId_DateEnvoi",
                table: "MessagesPrives",
                newName: "IX_MessagesPrives_ExpediteurId_DestinataireId_DateEnvoi");

            migrationBuilder.RenameIndex(
                name: "IX_messages_prives_DestinataireId_EstLu",
                table: "MessagesPrives",
                newName: "IX_MessagesPrives_DestinataireId_EstLu");

            migrationBuilder.RenameIndex(
                name: "IX_lieux_reference_Ville",
                table: "LieuxReference",
                newName: "IX_LieuxReference_Ville");

            migrationBuilder.RenameIndex(
                name: "IX_formations_candidats_CandidatId_DateDebut",
                table: "FormationsCandidats",
                newName: "IX_FormationsCandidats_CandidatId_DateDebut");

            migrationBuilder.RenameIndex(
                name: "IX_experiences_professionnelles_CandidatId_DateDebut",
                table: "ExperiencesProfessionnelles",
                newName: "IX_ExperiencesProfessionnelles_CandidatId_DateDebut");

            migrationBuilder.RenameIndex(
                name: "IX_demandes_connexion_ExpediteurId_DestinataireId",
                table: "DemandesConnexion",
                newName: "IX_DemandesConnexion_ExpediteurId_DestinataireId");

            migrationBuilder.RenameIndex(
                name: "IX_demandes_connexion_DestinataireId",
                table: "DemandesConnexion",
                newName: "IX_DemandesConnexion_DestinataireId");

            migrationBuilder.RenameIndex(
                name: "IX_competences_profil_CandidatId_Nom",
                table: "CompetencesProfil",
                newName: "IX_CompetencesProfil_CandidatId_Nom");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Entretiens",
                table: "Entretiens",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Competences",
                table: "Competences",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Candidatures",
                table: "Candidatures",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PublicationsCandidats",
                table: "PublicationsCandidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OffresEmploiCompetences",
                table: "OffresEmploiCompetences",
                columns: new[] { "OffreEmploiId", "CompetenceId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_OffresEmploi",
                table: "OffresEmploi",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NotificationsCandidats",
                table: "NotificationsCandidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MessagesPrives",
                table: "MessagesPrives",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LieuxReference",
                table: "LieuxReference",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_JournauxSysteme",
                table: "JournauxSysteme",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FormationsCandidats",
                table: "FormationsCandidats",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExperiencesProfessionnelles",
                table: "ExperiencesProfessionnelles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DemandesConnexion",
                table: "DemandesConnexion",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompetencesProfil",
                table: "CompetencesProfil",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MessagesPrives_ExpediteurId",
                table: "MessagesPrives",
                column: "ExpediteurId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Candidatures_AspNetUsers_CandidatId",
                table: "Candidatures",
                column: "CandidatId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Candidatures_OffresEmploi_OffreEmploiId",
                table: "Candidatures",
                column: "OffreEmploiId",
                principalTable: "OffresEmploi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompetencesProfil_AspNetUsers_CandidatId",
                table: "CompetencesProfil",
                column: "CandidatId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DemandesConnexion_AspNetUsers_DestinataireId",
                table: "DemandesConnexion",
                column: "DestinataireId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DemandesConnexion_AspNetUsers_ExpediteurId",
                table: "DemandesConnexion",
                column: "ExpediteurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Entretiens_Candidatures_CandidatureId",
                table: "Entretiens",
                column: "CandidatureId",
                principalTable: "Candidatures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ExperiencesProfessionnelles_AspNetUsers_CandidatId",
                table: "ExperiencesProfessionnelles",
                column: "CandidatId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FormationsCandidats_AspNetUsers_CandidatId",
                table: "FormationsCandidats",
                column: "CandidatId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessagesPrives_AspNetUsers_DestinataireId",
                table: "MessagesPrives",
                column: "DestinataireId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessagesPrives_AspNetUsers_ExpediteurId",
                table: "MessagesPrives",
                column: "ExpediteurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationsCandidats_AspNetUsers_ActeurId",
                table: "NotificationsCandidats",
                column: "ActeurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationsCandidats_AspNetUsers_DestinataireId",
                table: "NotificationsCandidats",
                column: "DestinataireId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NotificationsCandidats_PublicationsCandidats_PublicationId",
                table: "NotificationsCandidats",
                column: "PublicationId",
                principalTable: "PublicationsCandidats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OffresEmploi_AspNetUsers_RecruteurId",
                table: "OffresEmploi",
                column: "RecruteurId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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

            migrationBuilder.AddForeignKey(
                name: "FK_PublicationsCandidats_AspNetUsers_CandidatId",
                table: "PublicationsCandidats",
                column: "CandidatId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
