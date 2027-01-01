using System.ComponentModel.DataAnnotations;
using Recrutement.Web.Models;

namespace Recrutement.Web.ViewModels;

public class RegisterViewModel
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
    [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
    [StringLength(256)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [Display(Name = "Confirmation")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez choisir un profil.")]
    [Display(Name = "Profil d'inscription")]
    public string RoleChoisi { get; set; } = Roles.Candidat;

    [Range(typeof(bool), "true", "true", ErrorMessage = "Vous devez accepter la politique de confidentialité RGPD.")]
    [Display(Name = "Consentement RGPD")]
    public bool ConsentementRgpd { get; set; }

    [Display(Name = "Afficher mon profil dans la communauté candidat")]
    public bool ProfilVisible { get; set; }

    [StringLength(160, ErrorMessage = "L'accroche ne peut pas dépasser 160 caractères.")]
    [Display(Name = "Courte présentation (facultative)")]
    public string AccrocheProfil { get; set; } = string.Empty;
}
