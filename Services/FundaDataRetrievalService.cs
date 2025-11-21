namespace FundaBackendAssignment.Services;

using Microsoft.AspNetCore.WebUtilities;

public class FundaDataRetrievalService : IFundaDataRetrievalService {
    private readonly HttpClient _client;

    public FundaDataRetrievalService(IHttpClientFactory httpClientFactory, IConfiguration configuration) {
        _client = httpClientFactory.CreateClient();
        _client.BaseAddress = new Uri($"http://partnerapi.funda.nl/feeds/Aanbod.svc/{configuration["key"]}/");
    }

    public async Task<string> GetTopMakelaarDataAsync() {
        string queryParameters = QueryHelpers.AddQueryString(string.Empty, new Dictionary<string, string?> {
            { "type", "koop" },
            { "zo", "/amsterdam/" },
            { "page", "1" },
            { "pagesize", "25" }
        });
        HttpResponseMessage res = await _client.GetAsync(queryParameters);
        return await res.Content.ReadAsStringAsync();
    }

    public Task<string> GetTopMakelaarWithGardenDataAsync() {
        throw new NotImplementedException();
    }
}
