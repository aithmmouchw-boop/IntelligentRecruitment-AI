using System.ComponentModel.DataAnnotations;
using Recrutement.Web.Models;

namespace Recrutement.Web.ViewModels;

public class ProfilCandidatViewModel
{
    public ApplicationUser Utilisateur { get; set; } = new();
    public int NombreConnexions { get; set; }
    public List<PublicationCandidat> Publications { get; set; } = new();
    public List<CompetenceProfil> Competences { get; set; } = new();
    public List<ExperienceProfessionnelle> Experiences { get; set; } = new();
    public List<FormationCandidat> Formations { get; set; } = new();
    public PublicationCandidatCreateViewModel NouvellePublication { get; set; } = new();
    public CompetenceProfilCreateViewModel NouvelleCompetence { get; set; } = new();
    public ExperienceProfessionnelleCreateViewModel NouvelleExperience { get; set; } = new();
    public FormationCandidatCreateViewModel NouvelleFormation { get; set; } = new();
}

public class ProfilPublicCandidatViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string AccrocheProfil { get; set; } = string.Empty;
    public int NombreConnexions { get; set; }
    public string Relation { get; set; } = "Aucune";
    public bool PartageContenu { get; set; }
    public List<PublicationCandidat> Publications { get; set; } = new();
    public List<CompetenceProfil> Competences { get; set; } = new();
    public List<ExperienceProfessionnelle> Experiences { get; set; } = new();
    public List<FormationCandidat> Formations { get; set; } = new();
}

public class PublicationCandidatCreateViewModel
{
    [Required(ErrorMessage = "Le texte de la publication est obligatoire.")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "La publication ne peut pas dépasser 2000 caractères.")]
    [Display(Name = "Partager une actualité")]
    public string Contenu { get; set; } = string.Empty;
}

public class CompetenceProfilCreateViewModel
{
    [Required(ErrorMessage = "Saisissez une compétence.")]
    [StringLength(100)]
    [Display(Name = "Compétence")]
    public string Nom { get; set; } = string.Empty;

    [Range(1, 4)]
    [Display(Name = "Niveau")]
    public int Niveau { get; set; } = 2;
}

public class ExperienceProfessionnelleCreateViewModel
{
    [Required(ErrorMessage = "Le poste est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Poste")]
    public string Poste { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'entreprise est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Entreprise")]
    public string Entreprise { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Lieu")]
    public string Lieu { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime DateDebut { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Date de fin")]
    public DateTime? DateFin { get; set; }

    [Display(Name = "J'occupe actuellement ce poste")]
    public bool PosteActuel { get; set; }
}

public class FormationCandidatCreateViewModel
{
    [Required(ErrorMessage = "L'établissement est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Établissement")]
    public string Etablissement { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le diplôme est obligatoire.")]
    [StringLength(150)]
    [Display(Name = "Diplôme")]
    public string Diplome { get; set; } = string.Empty;

    [StringLength(120)]
    [Display(Name = "Domaine d'études")]
    public string Domaine { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date de début")]
    public DateTime DateDebut { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Date de fin prévue ou réelle")]
    public DateTime? DateFin { get; set; }
}
