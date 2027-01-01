namespace Recrutement.Web.ViewModels;

public class CandidatDashboardViewModel
{
    public string Prenom { get; set; } = string.Empty;
    public int TotalCandidatures { get; set; }
    public int CandidaturesEnCours { get; set; }
    public int CandidaturesAcceptees { get; set; }
    public int CandidaturesRefusees { get; set; }
    public List<CandidatureItemViewModel> CandidaturesRecentes { get; set; } = new();
    public List<OffreListItemViewModel> OffresRecentes { get; set; } = new();
    public List<CandidatPublicViewModel> NouveauxCandidats { get; set; } = new();
    public string MotsClesJooble { get; set; } = "emploi";
    public JoobleSearchViewModel ResultatsJooble { get; set; } = new();
}

public class CandidatPublicViewModel
{
    public string UserId { get; set; } = string.Empty;
    public bool ProfilVisible { get; set; }
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string AccrocheProfil { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public string Relation { get; set; } = "Aucune";
}
