using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SystemsController(LegacyCatalogQueries catalog) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("search")]
    [EnableRateLimiting(ApiLimits.CatalogSearch)]
    [RequestSizeLimit(32 * 1024)]
    public async Task<IActionResult> Search([FromBody] SystemsFilter filter, CancellationToken ct, int page = 1, int pageSize = 250)
    {
        if (page is < 1 or > 10000 || pageSize is < 1 or > 250 || !catalog.Valid(filter)) return BadRequest();
        return Ok(await catalog.SystemsAsync(filter, page, pageSize, ct));
    }
}
