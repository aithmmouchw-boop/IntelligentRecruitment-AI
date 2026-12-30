using System.Net;
using System.Net.Mail;
using Recrutement.Web.Data;
using Recrutement.Web.Models;

namespace Recrutement.Web.Services;

public interface IEmailService
{
    bool EstConfigure { get; }
    Task EnvoyerEmailAsync(string destinataire, string sujet, string contenu);

    /// <summary>Notification non bloquante : un échec SMTP est seulement journalisé.</summary>
    Task EssayerNotifierAsync(string destinataire, string sujet, string contenu);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public EmailService(
        ILogger<EmailService> logger,
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _logger = logger;
        _context = context;
        _configuration = configuration;
    }

    public bool EstConfigure =>
        !string.IsNullOrWhiteSpace(_configuration["Email:SmtpUsername"]) &&
        !string.IsNullOrWhiteSpace(_configuration["Email:SmtpPassword"]);

    public async Task EssayerNotifierAsync(string destinataire, string sujet, string contenu)
    {
        try
        {
            await EnvoyerEmailAsync(destinataire, sujet.ReplaceLineEndings(" "), contenu);
        }
        catch (Exception ex) when (ex is SmtpException or InvalidOperationException or FormatException)
        {
            _logger.LogWarning(ex, "Notification non envoyée à {Destinataire}", destinataire);
        }
    }

    public async Task EnvoyerEmailAsync(string destinataire, string sujet, string contenu)
    {
        if (EstConfigure)
        {
            var utilisateur = _configuration["Email:SmtpUsername"]!;
            var expediteur = _configuration["Email:From"] ?? utilisateur;
            var hote = _configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
            var port = int.TryParse(_configuration["Email:SmtpPort"], out var configuredPort)
                ? configuredPort
                : 587;

            using var message = new MailMessage(expediteur, destinataire, sujet, contenu)
            {
                IsBodyHtml = true
            };
            using var smtp = new SmtpClient(hote, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(utilisateur, _configuration["Email:SmtpPassword"])
            };
            await smtp.SendMailAsync(message);
            _logger.LogInformation("E-mail envoyé via SMTP à {Destinataire} | Sujet: {Sujet}", destinataire, sujet);
        }
        else
        {
            _logger.LogInformation("E-mail simulé (SMTP non configuré) vers {Destinataire} | Sujet: {Sujet}", destinataire, sujet);
        }

        _context.JournauxSysteme.Add(new JournalSysteme
        {
            Niveau = "Info",
            Source = "EmailService",
            Message = $"{(EstConfigure ? "E-mail envoyé" : "E-mail simulé")} à {destinataire} : {sujet}",
            Horodatage = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}
