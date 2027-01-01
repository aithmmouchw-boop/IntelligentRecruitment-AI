namespace Recrutement.Web.Models;

public enum TypeNotificationCandidat
{
    NouvellePublication = 1
}

public class NotificationCandidat
{
    public int Id { get; set; }
    public string DestinataireId { get; set; } = string.Empty;
    public ApplicationUser? Destinataire { get; set; }
    public string ActeurId { get; set; } = string.Empty;
    public ApplicationUser? Acteur { get; set; }
    public int PublicationId { get; set; }
    public PublicationCandidat? Publication { get; set; }
    public TypeNotificationCandidat Type { get; set; } = TypeNotificationCandidat.NouvellePublication;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public bool EstLue { get; set; }
}
