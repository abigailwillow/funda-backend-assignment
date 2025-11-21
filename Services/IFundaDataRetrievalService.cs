namespace FundaBackendAssignment.Services;

using FundaBackendAssignment.Models;

public interface IFundaDataRetrievalService {
    Task<List<Makelaar>> GetTopMakelaarDataAsync(bool hasGarden = false);
}
