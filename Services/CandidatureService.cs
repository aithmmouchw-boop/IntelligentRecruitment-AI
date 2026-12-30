using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public interface ICandidatureService
{
    Task<(bool Succes, string Message)> PostulerAsync(int offreId, string candidatId, string lettreMotivation, IFormFile cvFichier);
    Task<List<CandidatureItemViewModel>> GetCandidaturesCandidatAsync(string candidatId);
    Task<List<CandidatureItemViewModel>> GetCandidaturesRecruteurAsync(string recruteurId);
    Task<bool> ChangerStatutAsync(int candidatureId, StatutCandidature nouveauStatut, string recruteurId);
    Task<(byte[] Contenu, string NomOriginal)?> TelechargerCvAsync(int candidatureId, string recruteurId);
}

public class CandidatureService : ICandidatureService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IEmailService _emailService;
    private const long TailleMaxOctets = 5 * 1024 * 1024;

    public CandidatureService(
        ApplicationDbContext context,
        IWebHostEnvironment env,
        IEmailService emailService)
    {
        _context = context;
        _env = env;
        _emailService = emailService;
    }

    public async Task<(bool Succes, string Message)> PostulerAsync(
        int offreId,
        string candidatId,
        string lettreMotivation,
        IFormFile cvFichier)
    {
        var aujourdHui = DateTime.Today;
        var offre = await _context.OffresEmploi
            .FirstOrDefaultAsync(o => o.Id == offreId && o.EstOuverte && o.DateLimite >= aujourdHui);
        if (offre == null)
            return (false, "Cette offre n'est plus disponible.");

        var dejaPostule = await _context.Candidatures
            .AnyAsync(c => c.OffreEmploiId == offreId && c.CandidatId == candidatId);
        if (dejaPostule)
            return (false, "Vous avez déjà postulé à cette offre.");

        if (cvFichier == null || cvFichier.Length == 0)
            return (false, "Veuillez joindre votre CV au format PDF.");

        if (cvFichier.Length > TailleMaxOctets)
            return (false, "Le CV ne doit pas dépasser 5 Mo.");

        if (!Path.GetExtension(cvFichier.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            return (false, "Seuls les fichiers PDF sont acceptés.");

        if (!await ContientSignaturePdfAsync(cvFichier))
            return (false, "Le fichier joint n'est pas un PDF valide.");

        var dossierCvs = Path.Combine(_env.ContentRootPath, "Storage", "cvs");
        Directory.CreateDirectory(dossierCvs);

        var nomGuid = $"{Guid.NewGuid()}.pdf";
        var cheminComplet = Path.Combine(dossierCvs, nomGuid);

        await using (var stream = new FileStream(cheminComplet, FileMode.Create))
        {
            await cvFichier.CopyToAsync(stream);
        }

        var candidature = new Candidature
        {
            OffreEmploiId = offreId,
            CandidatId = candidatId,
            LettreMotivation = lettreMotivation.Trim(),
            CvNomOriginal = Path.GetFileName(cvFichier.FileName),
            CvNomStockageGuid = nomGuid,
            CvTailleOctets = cvFichier.Length,
            Statut = StatutCandidature.Recue,
            DateDepot = DateTime.UtcNow
        };

        _context.Candidatures.Add(candidature);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (File.Exists(cheminComplet)) File.Delete(cheminComplet);
            return (false, "Votre candidature n'a pas pu être enregistrée. Vérifiez qu'elle n'a pas déjà été envoyée.");
        }

        var candidat = await _context.Users.FindAsync(candidatId);
        if (candidat?.Email != null)
        {
            await _emailService.EssayerNotifierAsync(
                candidat.Email,
                $"Confirmation de candidature — {offre.Titre}",
                "Votre dossier a bien été enregistré.");
        }

        return (true, "Votre candidature a été envoyée avec succès.");
    }

    private static async Task<bool> ContientSignaturePdfAsync(IFormFile fichier)
    {
        await using var stream = fichier.OpenReadStream();
        var entete = new byte[Math.Min(1024, (int)fichier.Length)];
        var lus = await stream.ReadAsync(entete);
        return entete.AsSpan(0, lus).IndexOf("%PDF-"u8) >= 0;
    }

    public async Task<List<CandidatureItemViewModel>> GetCandidaturesCandidatAsync(string candidatId)
    {
        return await _context.Candidatures
            .AsNoTracking()
            .Include(c => c.OffreEmploi)
            .Where(c => c.CandidatId == candidatId)
            .OrderByDescending(c => c.DateDepot)
            .Select(c => new CandidatureItemViewModel
            {
                Id = c.Id,
                OffreEmploiId = c.OffreEmploiId,
                OffreTitre = c.OffreEmploi != null ? c.OffreEmploi.Titre : "Offre",
                OffreLieu = c.OffreEmploi != null ? c.OffreEmploi.Lieu : "",
                LettreMotivation = c.LettreMotivation,
                CvNomOriginal = c.CvNomOriginal,
                CvTailleKo = c.CvTailleOctets / 1024,
                Statut = c.Statut,
                DateDepot = c.DateDepot
            })
            .ToListAsync();
    }

    public async Task<List<CandidatureItemViewModel>> GetCandidaturesRecruteurAsync(string recruteurId)
    {
        return await _context.Candidatures
            .AsNoTracking()
            .Include(c => c.OffreEmploi)
            .Include(c => c.Candidat)
            .Where(c => c.OffreEmploi != null && c.OffreEmploi.RecruteurId == recruteurId)
            .OrderByDescending(c => c.DateDepot)
            .Select(c => new CandidatureItemViewModel
            {
                Id = c.Id,
                OffreEmploiId = c.OffreEmploiId,
                OffreTitre = c.OffreEmploi != null ? c.OffreEmploi.Titre : "Offre",
                OffreLieu = c.OffreEmploi != null ? c.OffreEmploi.Lieu : "",
                CandidatNomComplet = c.Candidat != null ? $"{c.Candidat.Prenom} {c.Candidat.Nom}" : "",
                CandidatEmail = c.Candidat != null ? (c.Candidat.Email ?? "") : "",
                LettreMotivation = c.LettreMotivation,
                CvNomOriginal = c.CvNomOriginal,
                CvTailleKo = c.CvTailleOctets / 1024,
                Statut = c.Statut,
                DateDepot = c.DateDepot
            })
            .ToListAsync();
    }

    public async Task<bool> ChangerStatutAsync(int candidatureId, StatutCandidature nouveauStatut, string recruteurId)
    {
        if (!Enum.IsDefined(nouveauStatut)) return false;
        var candidature = await _context.Candidatures
            .Include(c => c.OffreEmploi)
            .Include(c => c.Candidat)
            .FirstOrDefaultAsync(c => c.Id == candidatureId && c.OffreEmploi != null && c.OffreEmploi.RecruteurId == recruteurId);

        if (candidature == null) return false;

        candidature.Statut = nouveauStatut;
        await _context.SaveChangesAsync();

        if (candidature.Candidat?.Email != null && candidature.OffreEmploi != null)
        {
            await _emailService.EssayerNotifierAsync(
                candidature.Candidat.Email,
                $"Mise à jour de candidature — {candidature.OffreEmploi.Titre}",
                $"Nouveau statut : {nouveauStatut.Libelle()}");
        }

        return true;
    }

    public async Task<(byte[] Contenu, string NomOriginal)?> TelechargerCvAsync(int candidatureId, string recruteurId)
    {
        var candidature = await _context.Candidatures
            .AsNoTracking()
            .Include(c => c.OffreEmploi)
            .FirstOrDefaultAsync(c => c.Id == candidatureId && c.OffreEmploi != null && c.OffreEmploi.RecruteurId == recruteurId);

        if (candidature == null) return null;

        var chemin = Path.Combine(_env.ContentRootPath, "Storage", "cvs", candidature.CvNomStockageGuid);
        if (!File.Exists(chemin)) return null;

        var bytes = await File.ReadAllBytesAsync(chemin);
        return (bytes, candidature.CvNomOriginal);
    }
}
