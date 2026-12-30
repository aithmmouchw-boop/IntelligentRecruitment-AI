namespace Recrutement.Web.Models;

public class OffreEmploi
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Departement { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public int? LieuReferenceId { get; set; }
    public LieuReference? LieuReference { get; set; }
    public TypeContrat TypeContrat { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Prerequis { get; set; } = string.Empty;
    public int NombrePostes { get; set; } = 1;
    public DateTime DateLimite { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public bool EstOuverte { get; set; } = true;

    public string RecruteurId { get; set; } = string.Empty;
    public ApplicationUser? Recruteur { get; set; }

    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    public ICollection<Competence> Competences { get; set; } = new List<Competence>();
}
