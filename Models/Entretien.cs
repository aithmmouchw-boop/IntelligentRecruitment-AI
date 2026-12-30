using System.ComponentModel.DataAnnotations;
namespace Recrutement.Web.Models;

public enum ModeEntretien
{
    [Display(Name = "Visioconférence")] Visio = 0,
    [Display(Name = "Présentiel")] Presentiel = 1,
    [Display(Name = "Téléphonique")] Telephonique = 2
}

public enum StatutEntretien
{
    [Display(Name = "Planifié")] Planifie = 0,
    [Display(Name = "Terminé")] Termine = 1,
    [Display(Name = "Annulé")] Annule = 2
}

public class Entretien
{
    public int Id { get; set; }

    public int CandidatureId { get; set; }
    public Candidature? Candidature { get; set; }

    public DateTime DateHeure { get; set; }
    public ModeEntretien Mode { get; set; } = ModeEntretien.Visio;
    public string LieuOuLien { get; set; } = string.Empty;
    public StatutEntretien Statut { get; set; } = StatutEntretien.Planifie;
    public string Commentaire { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
