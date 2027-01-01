using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Recrutement.Web.Models;

namespace Recrutement.Web.ViewModels;

public class RecruteurDashboardViewModel
{
    public int OffresActives { get; set; }
    public int OffresPubliees { get; set; }
    public int CandidaturesRecues { get; set; }
    public int CandidaturesAExaminer { get; set; }
    public int EntretiensPlanifies { get; set; }
    public int CandidatsRetenus { get; set; }
    public List<CandidatureItemViewModel> DernieresCandidatures { get; set; } = new();
    public List<EntretienItemViewModel> ProchainsEntretiens { get; set; } = new();
}

public class PostulerViewModel
{
    [Range(1, int.MaxValue)]
    public int OffreEmploiId { get; set; }
    public string OffreTitre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La lettre de motivation est obligatoire.")]
    [MinLength(20, ErrorMessage = "Minimum 20 caractères requis.")]
    [StringLength(5000, ErrorMessage = "Maximum 5 000 caractères.")]
    [Display(Name = "Lettre de motivation")]
    public string LettreMotivation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez joindre votre CV au format PDF (5 Mo max).")]
    [Display(Name = "CV (PDF uniquement, 5 Mo max)")]
    public IFormFile? CvFichier { get; set; }
}

public class CandidatureItemViewModel
{
    public int Id { get; set; }
    public int OffreEmploiId { get; set; }
    public string OffreTitre { get; set; } = string.Empty;
    public string OffreLieu { get; set; } = string.Empty;
    public string CandidatNomComplet { get; set; } = string.Empty;
    public string CandidatEmail { get; set; } = string.Empty;
    public string LettreMotivation { get; set; } = string.Empty;
    public string CvNomOriginal { get; set; } = string.Empty;
    public long CvTailleKo { get; set; }
    public StatutCandidature Statut { get; set; }
    public DateTime DateDepot { get; set; }
}

public class EntretienCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int CandidatureId { get; set; }
    public string CandidatNomComplet { get; set; } = string.Empty;
    public string OffreTitre { get; set; } = string.Empty;

    [Required]
    [Range(typeof(DateTime), "2000-01-01", "2100-01-01", ErrorMessage = "Date invalide.")]
    [Display(Name = "Date et heure")]
    public DateTime DateHeure { get; set; } = DateTime.Now.AddDays(3);

    [Required]
    [EnumDataType(typeof(ModeEntretien), ErrorMessage = "Modalité invalide.")]
    [Display(Name = "Modalité")]
    public ModeEntretien Mode { get; set; } = ModeEntretien.Visio;

    [Required(ErrorMessage = "Indiquez le lien visio ou la salle.")]
    [MinLength(2, ErrorMessage = "Saisissez au moins 2 caractères.")]
    [StringLength(300, ErrorMessage = "Maximum 300 caractères.")]
    [Display(Name = "Lien visio ou lieu")]
    public string LieuOuLien { get; set; } = string.Empty;

    [Display(Name = "Notes / Instructions")]
    [StringLength(2000, ErrorMessage = "Maximum 2 000 caractères.")]
    public string Commentaire { get; set; } = string.Empty;
}

public class EntretienUpdateViewModel
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }

    [EnumDataType(typeof(StatutEntretien), ErrorMessage = "Statut invalide.")]
    public StatutEntretien Statut { get; set; }

    [StringLength(2000, ErrorMessage = "Maximum 2 000 caractères.")]
    public string Commentaire { get; set; } = string.Empty;
}

public class EntretienItemViewModel
{
    public int Id { get; set; }
    public string OffreTitre { get; set; } = string.Empty;
    public string CandidatNomComplet { get; set; } = string.Empty;
    public DateTime DateHeure { get; set; }
    public ModeEntretien Mode { get; set; }
    public string LieuOuLien { get; set; } = string.Empty;
    public StatutEntretien Statut { get; set; }
    public string Commentaire { get; set; } = string.Empty;
}
