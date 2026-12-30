using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Recrutement.Web.Models;

public static class Libelles
{
    public static string Libelle(this Enum valeur) =>
        valeur.GetType().GetField(valeur.ToString())?
            .GetCustomAttribute<DisplayAttribute>()?.Name ?? valeur.ToString();

    public static string CouleurBadge(this StatutCandidature statut) => statut switch
    {
        StatutCandidature.Preselectionnee => "text-bg-primary",
        StatutCandidature.Entretien => "text-bg-info",
        StatutCandidature.Acceptee => "text-bg-success",
        StatutCandidature.Refusee => "text-bg-danger",
        _ => "text-bg-secondary"
    };
}
