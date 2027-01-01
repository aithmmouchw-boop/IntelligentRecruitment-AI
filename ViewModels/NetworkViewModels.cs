using System.ComponentModel.DataAnnotations;

namespace Recrutement.Web.ViewModels;

public class NetworkIndexViewModel
{
    public string? Recherche { get; set; }
    public List<CandidatPublicViewModel> Candidats { get; set; } = new();
    public List<DemandeConnexionItemViewModel> DemandesRecues { get; set; } = new();
    public List<DemandeConnexionItemViewModel> Connexions { get; set; } = new();
}

public class DemandeConnexionItemViewModel
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string Accroche { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}

public class MessagesViewModel
{
    public List<ConversationItemViewModel> Conversations { get; set; } = new();
}

public class ConversationItemViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public string DernierMessage { get; set; } = string.Empty;
    public DateTime DateDernierMessage { get; set; }
    public int NonLus { get; set; }
}

public class ConversationViewModel
{
    public string UserId { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public List<MessageItemViewModel> Messages { get; set; } = new();
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "Le message doit contenir entre 1 et 2000 caractères.")]
    public string NouveauMessage { get; set; } = string.Empty;
}

public class MessageItemViewModel
{
    public string ExpediteurId { get; set; } = string.Empty;
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateEnvoi { get; set; }
    public bool EstLu { get; set; }
}

public class NotificationsViewModel
{
    public List<DemandeConnexionItemViewModel> DemandesRecues { get; set; } = new();
    public List<ConversationItemViewModel> MessagesNonLus { get; set; } = new();
    public List<NotificationFeedItemViewModel> PublicationsConnexions { get; set; } = new();
    public List<NotificationFeedItemViewModel> OffresRecentes { get; set; } = new();
    public int NonLus { get; set; }
}

public class NotificationFeedItemViewModel
{
    public string ActeurId { get; set; } = string.Empty;
    public string NomActeur { get; set; } = string.Empty;
    public string Titre { get; set; } = string.Empty;
    public string Texte { get; set; } = string.Empty;
    public string? Lien { get; set; }
    public DateTime Date { get; set; }
}
