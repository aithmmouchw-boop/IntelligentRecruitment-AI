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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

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
                          join.ToTable("OffresEmploiCompetences");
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
