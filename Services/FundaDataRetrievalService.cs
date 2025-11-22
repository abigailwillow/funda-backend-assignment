namespace FundaBackendAssignment.Services;

using Microsoft.AspNetCore.WebUtilities;

using FundaBackendAssignment.Models;
using System.Net;

public class FundaDataRetrievalService : IFundaDataRetrievalService {
    private readonly static int maxAttempts = 10;
    private readonly static TimeSpan requestDelay = TimeSpan.FromMinutes(1);
    private readonly HttpClient _client;
    private readonly ILogger _logger;

    public FundaDataRetrievalService(ILogger<FundaDataRetrievalService> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory) {
        _logger = logger;
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri($"http://partnerapi.funda.nl/feeds/Aanbod.svc/json/{configuration["key"]}/");
    }

    public async Task<List<Makelaar>> GetTopMakelaarDataAsync(bool hasGarden) {
        AanbodResponse? response = null;
        List<Listing> listings = [];

        do {
            response = await GetAanbodResponse(hasGarden: hasGarden, page: response?.Paging.HuidigePagina + 1 ?? 1);
            listings.AddRange(response.Objects);
        }
        while (response?.Paging.HuidigePagina <= response?.Paging.AantalPaginas);

        List<Makelaar> makelaars = listings
            .GroupBy(listing => new { listing.MakelaarId, listing.MakelaarNaam })
            .Select(group => new Makelaar {
                MakelaarId = group.Key.MakelaarId,
                MakelaarNaam = group.Key.MakelaarNaam,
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

    private async Task<AanbodResponse> GetAanbodResponse(bool hasGarden, int page) {
        int attempts = 0;

        while (attempts++ < maxAttempts) {
            string queryParameters = BuildQueryString(hasGarden: hasGarden, page: page);
            HttpResponseMessage httpResponse = await _client.GetAsync(queryParameters);

            if (httpResponse.IsSuccessStatusCode) {
                AanbodResponse? response = await httpResponse.Content.ReadFromJsonAsync<AanbodResponse>();
                return response ?? throw new InvalidOperationException("Failed to deserialize Funda API response.");
            }

            _logger.LogWarning($"Funda API request failed with status code {(int)httpResponse.StatusCode} {httpResponse.StatusCode}. Attempt {attempts} of {maxAttempts}. Waiting {requestDelay.TotalSeconds} seconds.");
            await Task.Delay(requestDelay);
        }

        throw new HttpRequestException($"Request to Funda API failed after {maxAttempts} attempts.", null, HttpStatusCode.TooManyRequests);
    }
}
