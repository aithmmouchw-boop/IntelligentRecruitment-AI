using System.ComponentModel.DataAnnotations;
namespace Recrutement.Web.Models;

public enum StatutCandidature
{
    [Display(Name = "Reçue")] Recue = 0,
    [Display(Name = "Présélectionnée")] Preselectionnee = 1,
    [Display(Name = "Entretien")] Entretien = 2,
    [Display(Name = "Refusée")] Refusee = 3,
    [Display(Name = "Acceptée")] Acceptee = 4
}

public enum TypeContrat
{
    CDI = 0,
    CDD = 1,
    Stage = 2,
    Alternance = 3,
    Freelance = 4
}
