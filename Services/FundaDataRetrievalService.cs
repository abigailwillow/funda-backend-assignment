namespace FundaBackendAssignment.Services;

using Microsoft.AspNetCore.WebUtilities;

using FundaBackendAssignment.Models;

public class FundaDataRetrievalService : IFundaDataRetrievalService {
    private readonly HttpClient _client;
    // http://partnerapi.funda.nl/feeds/Aanbod.svc/[key]/?type=koop&zo=/amsterdam/tuin/&page=1&pagesize=25

    public FundaDataRetrievalService(IHttpClientFactory httpClientFactory, IConfiguration configuration) {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri($"http://partnerapi.funda.nl/feeds/Aanbod.svc/json/{configuration["key"]}/");
    }

    public async Task<List<Makelaar>> GetTopMakelaarDataAsync(bool hasGarden) {
        string queryParameters = BuildQueryString(hasGarden: hasGarden, page: 1);
        AanbodResponse? response = await _client.GetFromJsonAsync<AanbodResponse>(queryParameters) ?? throw new InvalidOperationException("Failed to retrieve data from Funda API.");
        
        List<Makelaar> makelaars = response.Objects
            .GroupBy(listing => listing.MakelaarId)
            .Select(group => new Makelaar {
                MakelaarId = group.Key,
                MakelaarNaam = group.First().MakelaarNaam,
                ListingCount = group.Count()
            })
            .OrderByDescending(makelaar => makelaar.ListingCount)
            .Take(10)
            .ToList();

        return makelaars;
    }

    private static string BuildQueryString(bool hasGarden, int page) {
        if (page <= 0) {
            throw new ArgumentOutOfRangeException(nameof(page), "Page number must be greater than zero.");
        }
        return QueryHelpers.AddQueryString(string.Empty, new Dictionary<string, string?> {
            { "type", "koop" },
            { "zo", $"/amsterdam/{(hasGarden ? "tuin" : string.Empty)}" },
            { "page", page.ToString() },
            { "pagesize", "25" }
        });
    }
}
