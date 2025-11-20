namespace FundaBackendAssignment.Models;

/// <summary>
/// A model representing the response from the /Aanbod.svc endpoint, containing only the array of objects (listings).
/// </summary>
public class AanbodResponse {
    public required Listing[] Objects { get; init; }
}