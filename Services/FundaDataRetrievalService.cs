namespace FundaBackendAssignment.Services;

using Microsoft.AspNetCore.WebUtilities;

public class FundaDataRetrievalService : IFundaDataRetrievalService {
    private readonly HttpClient _client;
    // http://partnerapi.funda.nl/feeds/Aanbod.svc/[key]/?type=koop&zo=/amsterdam/tuin/&page=1&pagesize=25

    public FundaDataRetrievalService(IHttpClientFactory httpClientFactory, IConfiguration configuration) {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri($"http://partnerapi.funda.nl/feeds/Aanbod.svc/{configuration["key"]}/");
    }

    public async Task<string> GetTopMakelaarDataAsync(bool hasGarden) {
        string queryParameters = BuildQueryString(hasGarden: hasGarden, page: 1);
        HttpResponseMessage res = await _client.GetAsync(queryParameters);
        return await res.Content.ReadAsStringAsync();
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
