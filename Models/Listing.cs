namespace FundaBackendAssignment.Models;

/// <summary>
/// Represents only the Makelaar details of a listing.
/// </summary>
public class Listing {
    public required int MakelaarId { get; init; }
    public required string MakelaarNaam { get; init; }
}
