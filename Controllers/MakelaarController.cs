namespace FundaBackendAssignment.Controllers;

using Microsoft.AspNetCore.Mvc;

using FundaBackendAssignment.Services;
using System.Net;

[Route("makelaars")]
public class MakelaarController(IFundaDataRetrievalService dataRetrievalService) : Controller {
    [HttpGet("top")]
    [Produces("application/json")]
    public async Task<IActionResult> GetTop(bool tuin) {
        try {
            return Ok(await dataRetrievalService.GetTopMakelaarDataAsync(hasGarden: tuin));
        } catch (HttpRequestException exception) {
            return StatusCode((int)(exception.StatusCode ?? HttpStatusCode.InternalServerError), new { error = exception.Message });
        } catch (Exception exception) {
            return StatusCode(500, new { error = exception.Message });
        }
    }
}
