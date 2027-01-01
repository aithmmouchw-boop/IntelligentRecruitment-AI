using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Recrutement.Web.Models;

namespace Recrutement.Web.ViewModels;

public class OffreCreateViewModel
{
    [Required(ErrorMessage = "L'intitulé du poste est obligatoire.")]
    [StringLength(200)]
    [Display(Name = "Intitulé du poste")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le service est obligatoire.")]
    [StringLength(120)]
    [Display(Name = "Service / Direction")]
    public string Departement { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le lieu est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une ville dans la liste.")]
    [Display(Name = "Lieu")]
    public int? LieuReferenceId { get; set; }

    [BindNever]
    public List<SelectListItem> LieuxDisponibles { get; set; } = new();

    [BindNever]
    public List<SelectListItem> CompetencesDisponibles { get; set; } = new();

    [Display(Name = "Compétences recherchées")]
    public List<int> CompetenceIds { get; set; } = new();
    public List<string> NouvellesCompetences { get; set; } = new();

    [Required]
    [EnumDataType(typeof(TypeContrat), ErrorMessage = "Type de contrat invalide.")]
    [Display(Name = "Type de contrat")]
    public TypeContrat TypeContrat { get; set; } = TypeContrat.CDI;

    [Range(1, 500, ErrorMessage = "Le nombre de postes doit être supérieur à 0.")]
    [Display(Name = "Nombre de postes")]
    public int NombrePostes { get; set; } = 1;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date limite")]
    public DateTime DateLimite { get; set; } = DateTime.UtcNow.AddMonths(1);

    [Required(ErrorMessage = "La description de la mission est obligatoire.")]
    [StringLength(10000, MinimumLength = 20)]
    [Display(Name = "Description de la mission")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Prérequis")]
    [StringLength(5000)]
    public string Prerequis { get; set; } = string.Empty;
}

public class OffreListItemViewModel
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Departement { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public List<string> Competences { get; set; } = new();
    public TypeContrat TypeContrat { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Prerequis { get; set; } = string.Empty;
    public int NombrePostes { get; set; }
    public DateTime DateLimite { get; set; }
    public bool EstOuverte { get; set; }
    public string RecruteurNomComplet { get; set; } = string.Empty;
    public bool AccepteCandidatures => EstOuverte && DateLimite.Date >= DateTime.Today;
}

public class PortailAccueilViewModel
{
    public LoginViewModel Login { get; set; } = new();
    public List<OffreListItemViewModel> OffresOuvertes { get; set; } = new();
    public int TotalPostes { get; set; }
    public int NombreLieux { get; set; }
}
