using Microsoft.AspNetCore.Mvc;

using FundaBackendAssignment.Models;
using FundaBackendAssignment.Services;

namespace FundaBackendAssignment.Controllers;

[Route("makelaar")]
public class MakelaarController(IFundaDataRetrievalService dataRetrievalService) : Controller {
    [HttpGet("top")]
    [Produces("application/xml")]
    public async Task<IActionResult> GetTop() {
        return Content(await dataRetrievalService.GetTopMakelaarDataAsync(), "application/xml");
    }

    [HttpGet("top-garden")]
    [Produces("application/xml")]
    public IActionResult GetTopGarden() {
        dataRetrievalService.GetTopMakelaarDataAsync(hasGarden: true);
        return Ok();
    }
}
