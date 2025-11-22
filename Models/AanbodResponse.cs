namespace FundaBackendAssignment.Models;

/// <summary>
/// Represents a limited portion of the response from the aanbod endpoint, containing only the array of listings and pagination information.
/// </summary>
public class AanbodResponse {
    public required Listing[] Objects { get; init; }
    public required PagingInfo Paging { get; init; }

    /// <summary>
    /// Represents only the makelaar details of a listing.
    /// </summary>
    public readonly struct Listing {
        public required int MakelaarId { get; init; }
        public required string MakelaarNaam { get; init; }
    }

    /// <summary>
    /// Represents the pagination information of the response.
    /// </summary>
    public readonly struct PagingInfo {
        public required int AantalPaginas { get; init; }
        public required int HuidigePagina { get; init; }
    }
}