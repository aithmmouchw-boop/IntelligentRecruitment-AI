using Recrutement.Web.Models;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public interface IOffreService
{
    Task<List<OffreListItemViewModel>> GetOffresOuvertesAsync(string? motCle = null, TypeContrat? contrat = null, string? lieu = null, int page = 1, int pageSize = 10);
    Task<int> CountOffresOuvertesAsync(string? motCle = null, TypeContrat? contrat = null, string? lieu = null);
    Task<List<OffreListItemViewModel>> GetOffresParRecruteurAsync(string recruteurId);
    Task<List<OffreListItemViewModel>> GetToutesOffresAsync();
    Task<List<LieuReference>> GetLieuxReferenceAsync();
    Task<List<Competence>> GetCompetencesAsync();
    Task<bool> ReferencesValidesAsync(int? lieuReferenceId, IReadOnlyCollection<int> competenceIds);
    Task<OffreListItemViewModel?> GetOffreByIdAsync(int id);
    Task<OffreCreateViewModel?> GetOffreForEditAsync(int id, string userId, bool estAdmin);
    Task<int> CreerOffreAsync(OffreCreateViewModel model, string recruteurId);
    Task<bool> ModifierOffreAsync(int id, OffreCreateViewModel model, string userId, bool estAdmin);
    Task<bool> BasculerStatutOffreAsync(int id, string userId, bool estAdmin);
    Task<bool> SupprimerOffreAsync(int id, string userId, bool estAdmin);
}
