using System.ComponentModel.DataAnnotations;
using Recrutement.Web.Models;

namespace Recrutement.Web.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalUtilisateurs { get; set; }
    public int UtilisateursActifs { get; set; }
    public int TotalOffres { get; set; }
    public int OffresOuvertes { get; set; }
    public int TotalCandidatures { get; set; }
    public int TotalEvenementsAudit { get; set; }
}

public class UtilisateurRoleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool EstVerrouille { get; set; }
}

public class CreerUtilisateurInterneViewModel
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
    [StringLength(256)]
    [EmailAddress]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe initial est obligatoire.")]
    [MinLength(8)]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe initial")]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Rôle interne")]
    public string Role { get; set; } = Models.Roles.Technicien;
}

public class CompteSupportViewModel
{
    public string Id { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool EstVerrouille { get; set; }
}

public class TechnicienDashboardViewModel
{
    public bool BaseSqlConnectee { get; set; }
    public bool EmailSmtpConfigure { get; set; }
    public int EmailsJournalises { get; set; }
    public bool StockageCvsDisponible { get; set; }
    public List<JournalSysteme> Journaux { get; set; } = new();
    public List<CompteSupportViewModel> Comptes { get; set; } = new();
    public List<Competence> Competences { get; set; } = new();
    public List<LieuReference> Lieux { get; set; } = new();
}
