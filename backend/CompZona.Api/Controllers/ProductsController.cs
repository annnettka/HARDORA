using CompZona.Api.DTO;
using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(
    CatalogReader reader, CatalogWriter writer, CatalogWorkbookImport importer, CatalogWorkbookExport exporter) : ControllerBase
{

    [AllowAnonymous]
    [HttpPost("search")]
    [EnableRateLimiting(ApiLimits.CatalogSearch)]
    [RequestSizeLimit(32 * 1024)]
    public async Task<ActionResult<SearchResponse>> Search([FromBody] SearchRequest body, CancellationToken ct)
    {
        if (!CatalogFilters.ValidPriceRange(body.price?.from, body.price?.to)) return BadRequest(new { message = "Некоректний діапазон цін." });
        if (body.filters is { } filters && (filters.Count > 32 ||
            filters.Any(filter => filter.Key.Length > 48 || filter.Value is null || filter.Value.Count > 16 ||
                filter.Value.Any(value => value is null || value.Length > 150))))
            return BadRequest(new { message = "Забагато значень фільтра." });
        return Ok(await reader.SearchAsync(body, ct));
    }

    [AllowAnonymous]
    [HttpGet]
    [EnableRateLimiting(ApiLimits.CatalogSearch)]
    public async Task<IActionResult> List(
        [FromQuery] string? q,
        [FromQuery] string? category,
        [FromQuery] string? brand,
        [FromQuery] string? tag,
        [FromQuery] string? sort,
        [FromQuery] string? productType,
        CancellationToken ct,
        int page = 1,
        int pageSize = 250,
        bool paged = false)
    {
        if (page is < 1 or > 10000 || pageSize is < 1 or > 250 || q?.Length > 150 ||
            category?.Length > 120 || brand?.Length > 120 || tag?.Length > 120 || productType?.Length > 64 || sort?.Length > 32)
            return BadRequest();
        var result = await reader.ListAsync(q, category, brand, tag, sort, productType, page, pageSize, paged, ct);
        return paged ? Ok(result) : Ok(result.Items);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Get(int id, CancellationToken ct) =>
        await reader.FindAsync(id, User.IsInRole(AdminCredentials.Role), ct) is { } product ? Ok(product) : NotFound();

    [AllowAnonymous]
    [HttpGet("similar/{id:int}")]
    [EnableRateLimiting(ApiLimits.CatalogSearch)]
    public async Task<IActionResult> Similar(int id, CancellationToken ct, int limit = 8, decimal priceDelta = 10000)
    {
        if (limit is < 1 or > 24 || !ProductPrice.IsValid(priceDelta))
            return BadRequest();
        return await reader.SimilarAsync(id, limit, priceDelta, ct) is { } products ? Ok(products) : NotFound();
    }

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AdminSaveDto dto, CancellationToken ct) =>
        Ok(await writer.CreateAsync(dto, ct));

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] AdminSaveDto dto, CancellationToken ct) =>
        await writer.UpdateAsync(id, dto, ct) is { } product ? Ok(product) : NotFound();

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Merge(int id, [FromBody] ProductMergeRequest body, CancellationToken ct) =>
        await writer.MergeAsync(id, body, ct) is { } product ? Ok(product) : NotFound();

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        byte[]? version = null;
        if (Request.Headers.TryGetValue("If-Match", out var header))
        {
            var value = header.ToString().Trim('"');
            if (value.Length is 0 or > 512) return BadRequest();
            try { version = Convert.FromBase64String(value); }
            catch (FormatException) { return BadRequest(); }
        }
        return await writer.DeleteAsync(id, ct, version) ? Ok(new { ok = true }) : NotFound();
    }

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpPost("import-excel")]
    [RequestSizeLimit(CatalogWorkbookFormat.MaxBytes + 64 * 1024)]
    public async Task<IActionResult> ImportExcel(IFormFile? file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest("Файл не завантажено.");
        if (file.Length > CatalogWorkbookFormat.MaxBytes)
            return StatusCode(StatusCodes.Status413PayloadTooLarge);

        await using var stream = file.OpenReadStream();
        try
        {
            return Ok(await importer.ImportAsync(stream, ct));
        }
        catch (CatalogWorkbookRowException invalid)
        {
            return BadRequest(invalid.Message);
        }
        catch (Exception ex) when (ex is InvalidDataException or System.Xml.XmlException or DocumentFormat.OpenXml.Packaging.OpenXmlPackageException)
        {
            return BadRequest("Некоректний файл Excel.");
        }
    }

    [Authorize(Policy = AdminCredentials.Role)]
    [HttpPost("export-excel")]
    [RequestSizeLimit(8 * 1024)]
    public async Task<IActionResult> ExportExcel([FromBody] ExportProductsExcelDto? filter, CancellationToken ct)
    {
        var workbook = await exporter.ExportAsync(filter, ct);
        return workbook is not null
            ? File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "products.xlsx")
            : UnprocessableEntity(new { message = "Забагато товарів. Звузьте фільтр експорту." });
    }

}
