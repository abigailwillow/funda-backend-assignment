namespace FundaBackendAssignment.Services;

public interface IFundaDataRetrievalService {
    Task<string> GetTopMakelaarDataAsync(bool hasGarden = false);
}
