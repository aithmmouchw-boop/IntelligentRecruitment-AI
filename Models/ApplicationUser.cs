using Microsoft.AspNetCore.Identity;

namespace Recrutement.Web.Models;

public class ApplicationUser : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public bool ConsentementRgpd { get; set; }
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    public ICollection<OffreEmploi> OffresPubliees { get; set; } = new List<OffreEmploi>();
    public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
}
