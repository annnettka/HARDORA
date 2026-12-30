using CompZona.Api.Features.Catalog;
using Microsoft.AspNetCore.Authorization;

namespace CompZona.Api.Controllers;

[AllowAnonymous]
[ApiController]
[Route("api/meta")]
public class MetaController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(CatalogTaxonomy.Metadata);
}
