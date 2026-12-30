using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public interface IEntretienService
{
    Task<EntretienCreateViewModel?> GetFormulaireEntretienAsync(int candidatureId, string recruteurId);
    Task<List<EntretienItemViewModel>> GetEntretiensCandidatAsync(string candidatId);
    Task<List<EntretienItemViewModel>> GetEntretiensRecruteurAsync(string recruteurId);
    Task<bool> PlanifierEntretienAsync(EntretienCreateViewModel model, string recruteurId);
    Task<bool> MettreAJourEntretienAsync(int entretienId, StatutEntretien statut, string commentaire, string recruteurId);
}

public class EntretienService : IEntretienService
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public EntretienService(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<EntretienCreateViewModel?> GetFormulaireEntretienAsync(int candidatureId, string recruteurId)
    {
        return await _context.Candidatures.AsNoTracking()
            .Where(c => c.Id == candidatureId && c.OffreEmploi != null && c.OffreEmploi.RecruteurId == recruteurId)
            .Select(c => new EntretienCreateViewModel
            {
                CandidatureId = c.Id,
                CandidatNomComplet = c.Candidat != null ? c.Candidat.Prenom + " " + c.Candidat.Nom : "Candidat",
                OffreTitre = c.OffreEmploi!.Titre,
                DateHeure = DateTime.Now.AddDays(3)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<EntretienItemViewModel>> GetEntretiensCandidatAsync(string candidatId)
    {
        return await _context.Entretiens
            .AsNoTracking()
            .Include(e => e.Candidature)!.ThenInclude(c => c!.OffreEmploi)
            .Where(e => e.Candidature != null && e.Candidature.CandidatId == candidatId)
            .OrderBy(e => e.DateHeure)
            .Select(e => new EntretienItemViewModel
            {
                Id = e.Id,
                OffreTitre = e.Candidature!.OffreEmploi!.Titre,
                DateHeure = e.DateHeure,
                Mode = e.Mode,
                LieuOuLien = e.LieuOuLien,
                Statut = e.Statut,
                Commentaire = e.Commentaire
            })
            .ToListAsync();
    }

    public async Task<List<EntretienItemViewModel>> GetEntretiensRecruteurAsync(string recruteurId)
    {
        return await _context.Entretiens
            .AsNoTracking()
            .Include(e => e.Candidature)!.ThenInclude(c => c!.OffreEmploi)
            .Include(e => e.Candidature)!.ThenInclude(c => c!.Candidat)
            .Where(e => e.Candidature != null && e.Candidature.OffreEmploi != null && e.Candidature.OffreEmploi.RecruteurId == recruteurId)
            .OrderBy(e => e.DateHeure)
            .Select(e => new EntretienItemViewModel
            {
                Id = e.Id,
                OffreTitre = e.Candidature!.OffreEmploi!.Titre,
                CandidatNomComplet = $"{e.Candidature.Candidat!.Prenom} {e.Candidature.Candidat.Nom}",
                DateHeure = e.DateHeure,
                Mode = e.Mode,
                LieuOuLien = e.LieuOuLien,
                Statut = e.Statut,
                Commentaire = e.Commentaire
            })
            .ToListAsync();
    }

    public async Task<bool> PlanifierEntretienAsync(EntretienCreateViewModel model, string recruteurId)
    {
        if (!Enum.IsDefined(model.Mode) || model.DateHeure <= DateTime.Now ||
            string.IsNullOrWhiteSpace(model.LieuOuLien) || model.LieuOuLien.Length > 300 ||
            model.Commentaire.Length > 2000)
            return false;
        var candidature = await _context.Candidatures
            .Include(c => c.OffreEmploi)
            .Include(c => c.Candidat)
            .FirstOrDefaultAsync(c => c.Id == model.CandidatureId && c.OffreEmploi != null && c.OffreEmploi.RecruteurId == recruteurId);

        if (candidature == null) return false;

        var entretien = new Entretien
        {
            CandidatureId = candidature.Id,
            DateHeure = model.DateHeure,
            Mode = model.Mode,
            LieuOuLien = model.LieuOuLien.Trim(),
            Commentaire = model.Commentaire.Trim(),
            Statut = StatutEntretien.Planifie
        };

        candidature.Statut = StatutCandidature.Entretien;
        _context.Entretiens.Add(entretien);
        await _context.SaveChangesAsync();

        if (candidature.Candidat?.Email != null && candidature.OffreEmploi != null)
        {
            await _emailService.EssayerNotifierAsync(
                candidature.Candidat.Email,
                $"Convocation à un entretien — {candidature.OffreEmploi.Titre}",
                $"Date : {model.DateHeure:dd/MM/yyyy HH:mm} ({model.Mode.Libelle()})");
        }

        return true;
    }

    public async Task<bool> MettreAJourEntretienAsync(int entretienId, StatutEntretien statut, string commentaire, string recruteurId)
    {
        if (!Enum.IsDefined(statut) || commentaire.Length > 2000) return false;
        var entretien = await _context.Entretiens
            .Include(e => e.Candidature)!.ThenInclude(c => c!.OffreEmploi)
            .FirstOrDefaultAsync(e => e.Id == entretienId && e.Candidature!.OffreEmploi!.RecruteurId == recruteurId);

        if (entretien == null) return false;

        entretien.Statut = statut;
        entretien.Commentaire = commentaire.Trim();
        await _context.SaveChangesAsync();
        return true;
    }
}
