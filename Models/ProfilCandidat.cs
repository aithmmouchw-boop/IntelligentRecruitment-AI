namespace Recrutement.Web.Models;

public class PublicationCandidat
{
    public int Id { get; set; }
    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser? Candidat { get; set; }
    public string Contenu { get; set; } = string.Empty;
    public DateTime DatePublication { get; set; } = DateTime.UtcNow;
}

public class CompetenceProfil
{
    public int Id { get; set; }
    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser? Candidat { get; set; }
    public string Nom { get; set; } = string.Empty;
    public int Niveau { get; set; } = 2;
}

public class ExperienceProfessionnelle
{
    public int Id { get; set; }
    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser? Candidat { get; set; }
    public string Poste { get; set; } = string.Empty;
    public string Entreprise { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public bool PosteActuel { get; set; }
}

public class FormationCandidat
{
    public int Id { get; set; }
    public string CandidatId { get; set; } = string.Empty;
    public ApplicationUser? Candidat { get; set; }
    public string Etablissement { get; set; } = string.Empty;
    public string Diplome { get; set; } = string.Empty;
    public string Domaine { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
}
