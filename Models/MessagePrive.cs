namespace Recrutement.Web.Models;

public class MessagePrive
{
    public int Id { get; set; }
    public string ExpediteurId { get; set; } = string.Empty;
    public ApplicationUser? Expediteur { get; set; }
    public string DestinataireId { get; set; } = string.Empty;
    public ApplicationUser? Destinataire { get; set; }
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; } = DateTime.UtcNow;
    public bool EstLu { get; set; }
}
