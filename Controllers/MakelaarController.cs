namespace FundaBackendAssignment.Controllers;

using Microsoft.AspNetCore.Mvc;

using FundaBackendAssignment.Services;

[Route("makelaar")]
public class MakelaarController(IFundaDataRetrievalService dataRetrievalService) : Controller {
    [HttpGet("top")]
    [Produces("application/json")]
    public async Task<IActionResult> GetTop(bool tuin) {
        try {
            return Ok(await dataRetrievalService.GetTopMakelaarDataAsync(hasGarden: tuin));
        } catch (Exception exception) {
            // TODO: Check if exception was caused by rate limiting and return 429 in that case
            return StatusCode(500, new { error = exception.Message });
        } 
    }
}
