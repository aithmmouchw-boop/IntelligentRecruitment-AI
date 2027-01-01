using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Recrutement.Web.ViewModels;

namespace Recrutement.Web.Services;

public interface IJoobleApiService
{
    Task<JoobleSearchViewModel> RechercherAsync(string motsCles, string lieu, CancellationToken cancellationToken = default);
}

public sealed class JoobleApiService : IJoobleApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;

    public JoobleApiService(IHttpClientFactory httpClientFactory, IConfiguration configuration, IMemoryCache cache)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _cache = cache;
    }

    public async Task<JoobleSearchViewModel> RechercherAsync(string motsCles, string lieu, CancellationToken cancellationToken = default)
    {
        var cleApi = _configuration["Jooble:ApiKey"];
        if (string.IsNullOrWhiteSpace(cleApi))
        {
            return new JoobleSearchViewModel
            {
                EstConfigure = false,
                Message = "L’API Jooble n’est pas configurée. Ajoutez Jooble:ApiKey dans User Secrets pour afficher les offres du Maroc."
            };
        }

        var termes = string.IsNullOrWhiteSpace(motsCles) ? "emploi" : motsCles.Trim();
        var emplacement = string.IsNullOrWhiteSpace(lieu) ? "Maroc" : lieu.Trim();
        var cleCache = $"jooble:{termes.ToUpperInvariant()}:{emplacement.ToUpperInvariant()}";
        if (_cache.TryGetValue(cleCache, out JoobleSearchViewModel? cached) && cached != null)
            return cached;

        var endpoint = (_configuration["Jooble:Endpoint"] ?? "https://ma.jooble.org/api").TrimEnd('/');
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{endpoint}/{Uri.EscapeDataString(cleApi)}")
        {
            Content = JsonContent.Create(new
            {
                keywords = termes,
                location = emplacement,
                page = 1,
                ResultOnPage = 6,
                companysearch = false
            })
        };

        try
        {
            var client = _httpClientFactory.CreateClient("JoobleApi");
            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var message = (int)response.StatusCode switch
                {
                    403 => "Jooble a refusé la clé API. Vérifiez qu’elle est valide pour le Maroc.",
                    429 => "La limite quotidienne de requêtes Jooble est atteinte. Réessayez demain.",
                    _ => "Les offres Jooble sont momentanément indisponibles. Réessayez plus tard."
                };
                return new JoobleSearchViewModel { EstConfigure = true, Message = message };
            }

            var donnees = await response.Content.ReadFromJsonAsync<JoobleApiResponse>(cancellationToken: cancellationToken);
            if (donnees == null)
                return new JoobleSearchViewModel { EstConfigure = true, Message = "Jooble n’a pas renvoyé de résultats lisibles." };

            var resultat = new JoobleSearchViewModel
            {
                EstConfigure = true,
                Total = donnees.TotalCount,
                Offres = donnees.Jobs.Select(job => new JoobleJobViewModel
                {
                    Titre = job.Title ?? "Offre d’emploi",
                    Lieu = job.Location ?? emplacement,
                    Extrait = job.Snippet ?? string.Empty,
                    Salaire = job.Salary ?? string.Empty,
                    Type = job.Type ?? string.Empty,
                    Entreprise = job.Company ?? "Entreprise",
                    Lien = Uri.TryCreate(job.Link, UriKind.Absolute, out var link) && link.Scheme == Uri.UriSchemeHttps ? link.ToString() : string.Empty,
                    DateMiseAJour = job.Updated
                }).Where(job => !string.IsNullOrWhiteSpace(job.Lien)).ToList()
            };
            _cache.Set(cleCache, resultat, TimeSpan.FromMinutes(30));
            return resultat;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            return new JoobleSearchViewModel
            {
                EstConfigure = true,
                Message = "Impossible de joindre Jooble pour le moment. Vérifiez la connexion Internet et réessayez."
            };
        }
    }

    private sealed class JoobleApiResponse
    {
        [JsonPropertyName("totalCount")] public int TotalCount { get; set; }
        [JsonPropertyName("jobs")] public List<JoobleApiJob> Jobs { get; set; } = new();
    }

    private sealed class JoobleApiJob
    {
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("location")] public string? Location { get; set; }
        [JsonPropertyName("snippet")] public string? Snippet { get; set; }
        [JsonPropertyName("salary")] public string? Salary { get; set; }
        [JsonPropertyName("type")] public string? Type { get; set; }
        [JsonPropertyName("company")] public string? Company { get; set; }
        [JsonPropertyName("link")] public string? Link { get; set; }
        [JsonPropertyName("updated")] public string? Updated { get; set; }
    }
}
