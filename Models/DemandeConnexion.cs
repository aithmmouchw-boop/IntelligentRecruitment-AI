namespace Recrutement.Web.Models;

public enum StatutDemandeConnexion
{
    EnAttente = 0,
    Acceptee = 1,
    Refusee = 2
}

public class DemandeConnexion
{
    public int Id { get; set; }
    public string ExpediteurId { get; set; } = string.Empty;
    public ApplicationUser? Expediteur { get; set; }
    public string DestinataireId { get; set; } = string.Empty;
    public ApplicationUser? Destinataire { get; set; }
    public StatutDemandeConnexion Statut { get; set; } = StatutDemandeConnexion.EnAttente;
    public DateTime DateDemande { get; set; } = DateTime.UtcNow;
    public DateTime? DateReponse { get; set; }
}
