using Microsoft.AspNetCore.Mvc;
using FundaBackendAssignment.Models;

namespace FundaBackendAssignment.Controllers;

[Route("makelaar")]
public class MakelaarController : Controller {
    [HttpGet("top")]
    [Produces("application/xml")]
    public IActionResult Top() {
        return Ok();
    }

    [HttpGet("top-garden")]
    [Produces("application/xml")]
    public IActionResult TopGarden() {
        return Ok();
    }
}
