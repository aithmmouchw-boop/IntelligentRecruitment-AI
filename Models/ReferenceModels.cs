namespace Recrutement.Web.Models;

public class Competence
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public ICollection<OffreEmploi> Offres { get; set; } = new List<OffreEmploi>();
}

public class LieuReference
{
    public int Id { get; set; }
    public string Ville { get; set; } = string.Empty;
    public ICollection<OffreEmploi> Offres { get; set; } = new List<OffreEmploi>();
}

public class JournalSysteme
{
    public int Id { get; set; }
    public string Niveau { get; set; } = "Info";
    public string Source { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Horodatage { get; set; } = DateTime.UtcNow;
}
