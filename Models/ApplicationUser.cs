using Microsoft.AspNetCore.Identity;

namespace Recrutement.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public bool ConsentementRgpd { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    public bool ProfilVisible { get; set; }
    public bool ContenuProfilVisible { get; set; }
    public DateTime? DerniereConsultationNotifications { get; set; }
    public string AccrocheProfil { get; set; } = string.Empty;

    public ICollection<OffreEmploi> OffresPubliees { get; set; } = new List<OffreEmploi>();
    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    public ICollection<DemandeConnexion> DemandesConnexionEnvoyees { get; set; } = new List<DemandeConnexion>();
    public ICollection<DemandeConnexion> DemandesConnexionRecues { get; set; } = new List<DemandeConnexion>();
    public ICollection<MessagePrive> MessagesEnvoyes { get; set; } = new List<MessagePrive>();
    public ICollection<MessagePrive> MessagesRecus { get; set; } = new List<MessagePrive>();
    public ICollection<PublicationCandidat> Publications { get; set; } = new List<PublicationCandidat>();
    public ICollection<CompetenceProfil> CompetencesProfil { get; set; } = new List<CompetenceProfil>();
    public ICollection<ExperienceProfessionnelle> Experiences { get; set; } = new List<ExperienceProfessionnelle>();
    public ICollection<FormationCandidat> Formations { get; set; } = new List<FormationCandidat>();
    public ICollection<NotificationCandidat> NotificationsRecues { get; set; } = new List<NotificationCandidat>();
    public ICollection<NotificationCandidat> NotificationsDeclenchees { get; set; } = new List<NotificationCandidat>();
}
