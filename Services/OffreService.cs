using Microsoft.EntityFrameworkCore;
using Recrutement.Web.Data;
using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public class OffreService : IOffreService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;

    public OffreService(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    private IQueryable<OffreEmploi> BuildFilteredQuery(string? motCle, TypeContrat? contrat, string? lieu)
    {
        var aujourdHui = DateTime.Today;
        var query = _context.OffresEmploi
            .AsNoTracking()
            .Include(o => o.Recruteur)
            .Where(o => o.EstOuverte && o.DateLimite >= aujourdHui);

        if (!string.IsNullOrWhiteSpace(motCle))
        {
            var terme = motCle.Trim();
            query = query.Where(o =>
                o.Titre.Contains(terme) ||
                o.Departement.Contains(terme) ||
                o.Description.Contains(terme));
        }

        if (contrat.HasValue)
        {
            query = query.Where(o => o.TypeContrat == contrat.Value);
        }

        if (!string.IsNullOrWhiteSpace(lieu))
        {
            query = query.Where(o => o.Lieu == lieu);
        }

        return query;
    }

    public async Task<int> CountOffresOuvertesAsync(string? motCle = null, TypeContrat? contrat = null, string? lieu = null)
    {
        return await BuildFilteredQuery(motCle, contrat, lieu).CountAsync();
    }

    public Task<List<LieuReference>> GetLieuxReferenceAsync() =>
        _context.LieuxReference.AsNoTracking().OrderBy(l => l.Ville).ToListAsync();

    public Task<List<Competence>> GetCompetencesAsync() =>
        _context.Competences.AsNoTracking().OrderBy(c => c.Nom).ToListAsync();

    public async Task<bool> ReferencesValidesAsync(int? lieuReferenceId, IReadOnlyCollection<int> competenceIds)
    {
        if (!lieuReferenceId.HasValue || !await _context.LieuxReference.AnyAsync(l => l.Id == lieuReferenceId.Value))
            return false;

        var distinctIds = competenceIds.Distinct().ToArray();
        return distinctIds.Length == competenceIds.Count &&
               await _context.Competences.CountAsync(c => distinctIds.Contains(c.Id)) == distinctIds.Length;
    }

    public async Task<List<OffreListItemViewModel>> GetOffresOuvertesAsync(
        string? motCle = null,
        TypeContrat? contrat = null,
        string? lieu = null,
        int page = 1,
        int pageSize = 10)
    {
        var safePage = Math.Max(1, page);
        return await BuildFilteredQuery(motCle, contrat, lieu)
            .OrderByDescending(o => o.DateCreation)
            .Skip((safePage - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OffreListItemViewModel
            {
                Id = o.Id,
                Titre = o.Titre,
                Departement = o.Departement,
                Lieu = o.Lieu,
                Competences = o.Competences.Select(c => c.Nom).ToList(),
                TypeContrat = o.TypeContrat,
                Description = o.Description,
                Prerequis = o.Prerequis,
                NombrePostes = o.NombrePostes,
                DateLimite = o.DateLimite,
                EstOuverte = o.EstOuverte,
                RecruteurNomComplet = o.Recruteur != null
                    ? $"{o.Recruteur.Prenom} {o.Recruteur.Nom}"
                    : "Équipe Recrutement"
            })
            .ToListAsync();
    }

    public async Task<List<OffreListItemViewModel>> GetOffresParRecruteurAsync(string recruteurId)
    {
        return await _context.OffresEmploi
            .AsNoTracking()
            .Where(o => o.RecruteurId == recruteurId)
            .OrderByDescending(o => o.DateCreation)
            .Select(o => new OffreListItemViewModel
            {
                Id = o.Id,
                Titre = o.Titre,
                Departement = o.Departement,
                Lieu = o.Lieu,
                Competences = o.Competences.Select(c => c.Nom).ToList(),
                TypeContrat = o.TypeContrat,
                Description = o.Description,
                Prerequis = o.Prerequis,
                NombrePostes = o.NombrePostes,
                DateLimite = o.DateLimite,
                EstOuverte = o.EstOuverte,
                RecruteurNomComplet = "Moi"
            })
            .ToListAsync();
    }

    public async Task<List<OffreListItemViewModel>> GetToutesOffresAsync()
    {
        return await _context.OffresEmploi
            .AsNoTracking()
            .OrderByDescending(o => o.DateCreation)
            .Select(o => new OffreListItemViewModel
            {
                Id = o.Id,
                Titre = o.Titre,
                Lieu = o.Lieu,
                TypeContrat = o.TypeContrat,
                DateLimite = o.DateLimite,
                EstOuverte = o.EstOuverte,
                RecruteurNomComplet = o.Recruteur != null
                    ? o.Recruteur.Prenom + " " + o.Recruteur.Nom
                    : "Équipe Recrutement"
            })
            .ToListAsync();
    }

    public async Task<OffreListItemViewModel?> GetOffreByIdAsync(int id)
    {
        return await _context.OffresEmploi
            .AsNoTracking()
            .Include(o => o.Recruteur)
            .Where(o => o.Id == id)
            .Select(o => new OffreListItemViewModel
            {
                Id = o.Id,
                Titre = o.Titre,
                Departement = o.Departement,
                Lieu = o.Lieu,
                Competences = o.Competences.Select(c => c.Nom).ToList(),
                TypeContrat = o.TypeContrat,
                Description = o.Description,
                Prerequis = o.Prerequis,
                NombrePostes = o.NombrePostes,
                DateLimite = o.DateLimite,
                EstOuverte = o.EstOuverte,
                RecruteurNomComplet = o.Recruteur != null
                    ? $"{o.Recruteur.Prenom} {o.Recruteur.Nom}"
                    : "Équipe Recrutement"
            })
            .FirstOrDefaultAsync();
    }

    public async Task<OffreCreateViewModel?> GetOffreForEditAsync(int id, string userId, bool estAdmin)
    {
        var offre = await _context.OffresEmploi.AsNoTracking()
            .Include(o => o.Competences)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null || (!estAdmin && offre.RecruteurId != userId))
        {
            return null;
        }

        return new OffreCreateViewModel
        {
            Titre = offre.Titre,
            Departement = offre.Departement,
            LieuReferenceId = offre.LieuReferenceId ?? await _context.LieuxReference
                .Where(l => l.Ville == offre.Lieu).Select(l => (int?)l.Id).FirstOrDefaultAsync(),
            CompetenceIds = offre.Competences.Select(c => c.Id).ToList(),
            TypeContrat = offre.TypeContrat,
            NombrePostes = offre.NombrePostes,
            DateLimite = offre.DateLimite,
            Description = offre.Description,
            Prerequis = offre.Prerequis
        };
    }

    public async Task<int> CreerOffreAsync(OffreCreateViewModel model, string recruteurId)
    {
        var lieu = await _context.LieuxReference.SingleAsync(l => l.Id == model.LieuReferenceId);
        var competences = await _context.Competences.Where(c => model.CompetenceIds.Contains(c.Id)).ToListAsync();
        foreach (var nomBrut in model.NouvellesCompetences)
        {
            var nom = nomBrut?.Trim();
            if (string.IsNullOrWhiteSpace(nom) || nom.Length > 100) continue;
            var competence = await _context.Competences.FirstOrDefaultAsync(c => c.Nom.ToLower() == nom.ToLower());
            if (competence == null)
            {
                competence = new Competence { Nom = nom };
                _context.Competences.Add(competence);
            }
            if (competences.All(c => c.Nom.ToLower() != competence.Nom.ToLower())) competences.Add(competence);
        }
        var offre = new OffreEmploi
        {
            Titre = model.Titre.Trim(),
            Departement = model.Departement.Trim(),
            Lieu = lieu.Ville,
            LieuReferenceId = lieu.Id,
            TypeContrat = model.TypeContrat,
            NombrePostes = model.NombrePostes,
            DateLimite = model.DateLimite,
            Description = model.Description.Trim(),
            Prerequis = model.Prerequis.Trim(),
            EstOuverte = true,
            RecruteurId = recruteurId,
            DateCreation = DateTime.UtcNow
        };

        foreach (var competence in competences)
            offre.Competences.Add(competence);

        _context.OffresEmploi.Add(offre);
        await _context.SaveChangesAsync();
        return offre.Id;
    }

    public async Task<bool> ModifierOffreAsync(int id, OffreCreateViewModel model, string userId, bool estAdmin)
    {
        var offre = await _context.OffresEmploi.Include(o => o.Competences).FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null || (!estAdmin && offre.RecruteurId != userId))
        {
            return false;
        }

        offre.Titre = model.Titre.Trim();
        offre.Departement = model.Departement.Trim();
        var lieu = await _context.LieuxReference.SingleAsync(l => l.Id == model.LieuReferenceId);
        var competences = await _context.Competences.Where(c => model.CompetenceIds.Contains(c.Id)).ToListAsync();
        offre.Lieu = lieu.Ville;
        offre.LieuReferenceId = lieu.Id;
        offre.TypeContrat = model.TypeContrat;
        offre.NombrePostes = model.NombrePostes;
        offre.DateLimite = model.DateLimite;
        offre.Description = model.Description.Trim();
        offre.Prerequis = model.Prerequis.Trim();
        offre.Competences.Clear();
        foreach (var competence in competences)
            offre.Competences.Add(competence);

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> BasculerStatutOffreAsync(int id, string userId, bool estAdmin)
    {
        var offre = await _context.OffresEmploi.FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null || (!estAdmin && offre.RecruteurId != userId))
        {
            return false;
        }

        offre.EstOuverte = !offre.EstOuverte;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SupprimerOffreAsync(int id, string userId, bool estAdmin)
    {
        var offre = await _context.OffresEmploi.FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null || (!estAdmin && offre.RecruteurId != userId))
        {
            return false;
        }

        var cvStockes = await _context.Candidatures
            .Where(c => c.OffreEmploiId == id)
            .Select(c => c.CvNomStockageGuid)
            .ToListAsync();

        _context.OffresEmploi.Remove(offre);
        await _context.SaveChangesAsync();
        var dossierCvs = Path.Combine(_env.ContentRootPath, "Storage", "cvs");
        foreach (var nom in cvStockes)
        {
            if (Path.GetExtension(nom).Equals(".pdf", StringComparison.OrdinalIgnoreCase) &&
                Guid.TryParse(Path.GetFileNameWithoutExtension(nom), out _))
            {
                var chemin = Path.Combine(dossierCvs, nom);
                if (File.Exists(chemin)) File.Delete(chemin);
            }
        }
        return true;
    }
}
