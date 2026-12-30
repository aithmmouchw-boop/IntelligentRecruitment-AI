namespace Recrutement.Web.Models;

public class Candidature
{
    public int Id { get; set; }
    public int OffreEmploiId { get; set; }
    public OffreEmploi? OffreEmploi { get; set; }

    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser? Candidat { get; set; }

    public string LettreMotivation { get; set; } = string.Empty;
    public string CvNomOriginal { get; set; } = string.Empty;
    public string CvNomStockageGuid { get; set; } = string.Empty;
    public long CvTailleOctets { get; set; }

    public StatutCandidature Statut { get; set; } = StatutCandidature.Recue;
    public DateTime DateDepot { get; set; } = DateTime.UtcNow;
}
