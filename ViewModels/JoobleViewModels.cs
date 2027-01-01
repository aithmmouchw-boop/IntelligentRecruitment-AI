namespace Recrutement.Web.ViewModels;

public class JoobleJobViewModel
{
    public string Titre { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public string Extrait { get; set; } = string.Empty;
    public string Salaire { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Entreprise { get; set; } = string.Empty;
    public string Lien { get; set; } = string.Empty;
    public string? DateMiseAJour { get; set; }
}

public class JoobleSearchViewModel
{
    public bool EstConfigure { get; set; }
    public int Total { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<JoobleJobViewModel> Offres { get; set; } = new();
}
