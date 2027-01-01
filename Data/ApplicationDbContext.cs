using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Recrutement.Web.Models;

namespace Recrutement.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<OffreEmploi> OffresEmploi => Set<OffreEmploi>();
    public DbSet<Candidature> Candidatures => Set<Candidature>();
    public DbSet<Entretien> Entretiens => Set<Entretien>();
    public DbSet<Competence> Competences => Set<Competence>();
    public DbSet<LieuReference> LieuxReference => Set<LieuReference>();
    public DbSet<JournalSysteme> JournauxSysteme => Set<JournalSysteme>();
    public DbSet<DemandeConnexion> DemandesConnexion => Set<DemandeConnexion>();
    public DbSet<MessagePrive> MessagesPrives => Set<MessagePrive>();
    public DbSet<PublicationCandidat> PublicationsCandidats => Set<PublicationCandidat>();
    public DbSet<CompetenceProfil> CompetencesProfil => Set<CompetenceProfil>();
    public DbSet<ExperienceProfessionnelle> ExperiencesProfessionnelles => Set<ExperienceProfessionnelle>();
    public DbSet<FormationCandidat> FormationsCandidats => Set<FormationCandidat>();
    public DbSet<NotificationCandidat> NotificationsCandidats => Set<NotificationCandidat>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("utilisateurs");
        builder.Entity<IdentityRole>().ToTable("roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("utilisateurs_roles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("utilisateurs_revendications");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("roles_revendications");
        builder.Entity<IdentityUserLogin<string>>().ToTable("utilisateurs_connexions");
        builder.Entity<IdentityUserToken<string>>().ToTable("utilisateurs_jetons");
        builder.Entity<OffreEmploi>().ToTable("offres_emploi");
        builder.Entity<Candidature>().ToTable("candidatures");
        builder.Entity<Entretien>().ToTable("entretiens");
        builder.Entity<Competence>().ToTable("competences");
        builder.Entity<LieuReference>().ToTable("lieux_reference");
        builder.Entity<JournalSysteme>().ToTable("journaux_systeme");
        builder.Entity<DemandeConnexion>().ToTable("demandes_connexion");
        builder.Entity<MessagePrive>().ToTable("messages_prives");
        builder.Entity<PublicationCandidat>().ToTable("publications_candidats");
        builder.Entity<CompetenceProfil>().ToTable("competences_profil");
        builder.Entity<ExperienceProfessionnelle>().ToTable("experiences_professionnelles");
        builder.Entity<FormationCandidat>().ToTable("formations_candidats");
        builder.Entity<NotificationCandidat>().ToTable("notifications_candidats");

        // Tailles compatibles avec les limites d'index MySQL/MariaDB en utf8mb4.
        builder.Entity<ApplicationUser>().Property(u => u.Id).HasMaxLength(120);
        builder.Entity<IdentityRole>().Property(r => r.Id).HasMaxLength(120);
        builder.Entity<IdentityUserClaim<string>>().Property(c => c.UserId).HasMaxLength(120);
        builder.Entity<IdentityUserLogin<string>>().Property(l => l.UserId).HasMaxLength(120);
        builder.Entity<IdentityUserLogin<string>>().Property(l => l.LoginProvider).HasMaxLength(64);
        builder.Entity<IdentityUserLogin<string>>().Property(l => l.ProviderKey).HasMaxLength(64);
        builder.Entity<IdentityUserToken<string>>().Property(t => t.UserId).HasMaxLength(120);
        builder.Entity<IdentityUserToken<string>>().Property(t => t.LoginProvider).HasMaxLength(64);
        builder.Entity<IdentityUserToken<string>>().Property(t => t.Name).HasMaxLength(64);
        builder.Entity<IdentityUserRole<string>>().Property(r => r.UserId).HasMaxLength(120);
        builder.Entity<IdentityUserRole<string>>().Property(r => r.RoleId).HasMaxLength(120);
        builder.Entity<IdentityRoleClaim<string>>().Property(c => c.RoleId).HasMaxLength(120);
        builder.Entity<OffreEmploi>().Property(o => o.RecruteurId).HasMaxLength(120);
        builder.Entity<Candidature>().Property(c => c.CandidatId).HasMaxLength(120);

        builder.Entity<ApplicationUser>().Property(u => u.NormalizedUserName).HasMaxLength(191);
        builder.Entity<ApplicationUser>().Property(u => u.NormalizedEmail).HasMaxLength(191);
        builder.Entity<IdentityRole>().Property(r => r.NormalizedName).HasMaxLength(191);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.Nom).HasMaxLength(100).IsRequired();
            entity.Property(u => u.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(u => u.AccrocheProfil).HasMaxLength(160).IsRequired();
        });

        builder.Entity<DemandeConnexion>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.ExpediteurId).HasMaxLength(120);
            entity.Property(d => d.DestinataireId).HasMaxLength(120);
            entity.HasIndex(d => new { d.ExpediteurId, d.DestinataireId }).IsUnique();
            entity.HasOne(d => d.Expediteur).WithMany(u => u.DemandesConnexionEnvoyees)
                .HasForeignKey(d => d.ExpediteurId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(d => d.Destinataire).WithMany(u => u.DemandesConnexionRecues)
                .HasForeignKey(d => d.DestinataireId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MessagePrive>(entity =>
        {
            entity.HasKey(m => m.Id);
            entity.Property(m => m.ExpediteurId).HasMaxLength(120);
            entity.Property(m => m.DestinataireId).HasMaxLength(120);
            entity.Property(m => m.Contenu).HasMaxLength(2000).IsRequired();
            entity.HasIndex(m => new { m.DestinataireId, m.EstLu });
            entity.HasIndex(m => new { m.ExpediteurId, m.DestinataireId, m.DateEnvoi });
            entity.HasOne(m => m.Expediteur).WithMany(u => u.MessagesEnvoyes)
                .HasForeignKey(m => m.ExpediteurId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(m => m.Destinataire).WithMany(u => u.MessagesRecus)
                .HasForeignKey(m => m.DestinataireId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PublicationCandidat>(entity =>
        {
            entity.HasKey(post => post.Id);
            entity.Property(post => post.CandidatId).HasMaxLength(120);
            entity.Property(post => post.Contenu).HasMaxLength(2000).IsRequired();
            entity.HasIndex(post => new { post.CandidatId, post.DatePublication });
            entity.HasOne(post => post.Candidat).WithMany(user => user.Publications)
                .HasForeignKey(post => post.CandidatId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CompetenceProfil>(entity =>
        {
            entity.HasKey(skill => skill.Id);
            entity.Property(skill => skill.CandidatId).HasMaxLength(120);
            entity.Property(skill => skill.Nom).HasMaxLength(100).IsRequired();
            entity.HasIndex(skill => new { skill.CandidatId, skill.Nom }).IsUnique();
            entity.HasOne(skill => skill.Candidat).WithMany(user => user.CompetencesProfil)
                .HasForeignKey(skill => skill.CandidatId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ExperienceProfessionnelle>(entity =>
        {
            entity.HasKey(experience => experience.Id);
            entity.Property(experience => experience.CandidatId).HasMaxLength(120);
            entity.Property(experience => experience.Poste).HasMaxLength(150).IsRequired();
            entity.Property(experience => experience.Entreprise).HasMaxLength(150).IsRequired();
            entity.Property(experience => experience.Lieu).HasMaxLength(120);
            entity.Property(experience => experience.Description).HasMaxLength(2000);
            entity.HasIndex(experience => new { experience.CandidatId, experience.DateDebut });
            entity.HasOne(experience => experience.Candidat).WithMany(user => user.Experiences)
                .HasForeignKey(experience => experience.CandidatId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<FormationCandidat>(entity =>
        {
            entity.HasKey(education => education.Id);
            entity.Property(education => education.CandidatId).HasMaxLength(120);
            entity.Property(education => education.Etablissement).HasMaxLength(150).IsRequired();
            entity.Property(education => education.Diplome).HasMaxLength(150).IsRequired();
            entity.Property(education => education.Domaine).HasMaxLength(120);
            entity.HasIndex(education => new { education.CandidatId, education.DateDebut });
            entity.HasOne(education => education.Candidat).WithMany(user => user.Formations)
                .HasForeignKey(education => education.CandidatId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<NotificationCandidat>(entity =>
        {
            entity.HasKey(notification => notification.Id);
            entity.Property(notification => notification.DestinataireId).HasMaxLength(120);
            entity.Property(notification => notification.ActeurId).HasMaxLength(120);
            entity.HasIndex(notification => new { notification.DestinataireId, notification.EstLue, notification.DateCreation });
            entity.HasOne(notification => notification.Destinataire).WithMany(user => user.NotificationsRecues)
                .HasForeignKey(notification => notification.DestinataireId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(notification => notification.Acteur).WithMany(user => user.NotificationsDeclenchees)
                .HasForeignKey(notification => notification.ActeurId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(notification => notification.Publication).WithMany()
                .HasForeignKey(notification => notification.PublicationId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<OffreEmploi>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Titre).HasMaxLength(200).IsRequired();
            entity.Property(o => o.Departement).HasMaxLength(120).IsRequired();
            entity.Property(o => o.Lieu).HasMaxLength(120).IsRequired();
            entity.Property(o => o.Description).IsRequired();

            entity.HasOne(o => o.Recruteur)
                  .WithMany(u => u.OffresPubliees)
                  .HasForeignKey(o => o.RecruteurId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.LieuReference)
                  .WithMany(l => l.Offres)
                  .HasForeignKey(o => o.LieuReferenceId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(o => o.Competences)
                  .WithMany(c => c.Offres)
                  .UsingEntity<Dictionary<string, object>>(
                      "OffresEmploiCompetences",
                      right => right.HasOne<Competence>().WithMany().HasForeignKey("CompetenceId").OnDelete(DeleteBehavior.Cascade),
                      left => left.HasOne<OffreEmploi>().WithMany().HasForeignKey("OffreEmploiId").OnDelete(DeleteBehavior.Cascade),
                      join =>
                      {
                          join.ToTable("offres_emploi_competences");
                          join.HasKey("OffreEmploiId", "CompetenceId");
                      });
        });

        builder.Entity<Candidature>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.LettreMotivation).IsRequired();
            entity.Property(c => c.CvNomOriginal).HasMaxLength(255).IsRequired();
            entity.Property(c => c.CvNomStockageGuid).HasMaxLength(100).IsRequired();

            entity.HasIndex(c => new { c.OffreEmploiId, c.CandidatId }).IsUnique();

            entity.HasOne(c => c.OffreEmploi)
                  .WithMany(o => o.Candidatures)
                  .HasForeignKey(c => c.OffreEmploiId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Candidat)
                  .WithMany(u => u.Candidatures)
                  .HasForeignKey(c => c.CandidatId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Entretien>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LieuOuLien).HasMaxLength(300).IsRequired();
            entity.Property(e => e.Commentaire).HasMaxLength(2000);

            entity.HasOne(e => e.Candidature)
                  .WithMany()
                  .HasForeignKey(e => e.CandidatureId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Competence>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nom).HasMaxLength(100).IsRequired();
            entity.HasIndex(c => c.Nom).IsUnique();
        });

        builder.Entity<LieuReference>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Ville).HasMaxLength(120).IsRequired();
            entity.HasIndex(l => l.Ville).IsUnique();
        });

        builder.Entity<JournalSysteme>(entity =>
        {
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Niveau).HasMaxLength(20).IsRequired();
            entity.Property(j => j.Source).HasMaxLength(100).IsRequired();
            entity.Property(j => j.Message).HasMaxLength(1000).IsRequired();
        });
    }
}
