using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/peripherals")]
public class PeripheralsController(LegacyCatalogQueries catalog) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("search")]
    [EnableRateLimiting(ApiLimits.CatalogSearch)]
    [RequestSizeLimit(32 * 1024)]
    public async Task<ActionResult<SystemsSearchResponse>> Search([FromBody] SystemsSearchRequest request, CancellationToken ct)
    {
        if (!catalog.Valid(request)) return BadRequest();
        return Ok(await catalog.PeripheralsAsync(request, ct));
    }
}
