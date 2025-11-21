namespace FundaBackendAssignment.Models;

/// <summary>
/// Represents a real estate agent with the amount of listings they have.
/// </summary>
public class Makelaar {
    public required int MakelaarId { get; init; }
    public required string MakelaarNaam { get; init; }
    public required int ListingCount { get; set; }
}
