namespace FundaBackendAssignment.Services;

using System.Net;
using Microsoft.AspNetCore.WebUtilities;

using FundaBackendAssignment.Models;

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

    /// <summary>
    /// Returns the top 10 makelaars in Amsterdam sorted by their descending number of listings.
    /// </summary>
    /// <param name="hasGarden">Whether or not the listings must include a garden</param>
    /// <returns>A list containing only the top 10 makelaars with the most listings according to the given parameters</returns>
    public async Task<List<Makelaar>> GetTopMakelaarDataAsync(bool hasGarden) {
        AanbodResponse? response = null;
        List<AanbodResponse.Listing> listings = [];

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

    /// <summary>
    /// Helper method to build the query string for the Funda API request.
    /// </summary>
    /// <param name="hasGarden">Whether or not to include the 'tuin' parameter</param>
    /// <param name="page">Which page number to fetch</param>
    /// <returns>A string representing the query part of the URL</returns>
    /// <exception cref="ArgumentOutOfRangeException">Throws when the page number is invalid</exception>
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

    /// <summary>
    /// Get AanbodResponse from Funda API, automatically handles retries and timeout on failure.
    /// </summary>
    /// <param name="hasGarden">Whether or not to fetch only listings with a garden</param>
    /// <param name="page">Which page of the API to fetch</param>
    /// <returns>The response from the server, if we get a successful response</returns>
    /// <exception cref="InvalidOperationException">Throws if the data we get is not valid JSON data</exception>
    /// <exception cref="HttpRequestException">Throws if we have exhausted all our tries and we still have not received a successful HTTP response</exception>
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
