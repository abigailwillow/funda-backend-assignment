namespace FundaBackendAssignment.Services;

public interface IFundaDataRetrievalService {
    Task<string> GetTopMakelaarDataAsync();
    Task<string> GetTopMakelaarWithGardenDataAsync();
}
