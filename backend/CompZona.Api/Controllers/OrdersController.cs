using CompZona.Api.DTO;
using CompZona.Api.Features.AdminAuth;
using CompZona.Api.Features.Carts;
using CompZona.Api.Features.Orders;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Policy = AdminCredentials.Role)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class OrdersController(CheckoutService checkout, AdminOrderService orders) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? status,
        CancellationToken ct, int page = 1, int pageSize = 250, bool paged = false)
    {
        if (page is < 1 or > 10000 || pageSize is < 1 or > 250 || q?.Length > 200 || status?.Length > 24)
            return BadRequest();
        var result = await orders.ListAsync(q, status, page, pageSize, paged, ct);
        return paged ? Ok(result) : Ok(result.Items);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken ct) =>
        await orders.GetAsync(id, ct) is { } order ? Ok(order) : NotFound();

    [AllowAnonymous]
    [HttpPost("quote")]
    [EnableRateLimiting(ApiLimits.CheckoutQuote)]
    [RequestSizeLimit(32 * 1024)]
    public async Task<IActionResult> Quote([FromBody] QuoteOrderDto dto, CancellationToken ct) =>
        await checkout.QuoteAsync(dto, ct) is { } quote
            ? Ok(quote)
            : Conflict(new { code = "stock_unavailable", message = "Деякі товари більше недоступні. Оновіть кошик." });

    [AllowAnonymous]
    [HttpPost]
    [EnableRateLimiting(ApiLimits.Checkout)]
    [RequestSizeLimit(128 * 1024)]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto, CancellationToken ct)
    {
        var header = Request.Headers["X-Idempotency-Key"];
        var key = header.FirstOrDefault()?.Trim();
        if (header.Count > 1 || key is { Length: > 120 } ||
            (dto.Fulfillment is not null && string.IsNullOrEmpty(key)))
            return BadRequest();

        var result = await checkout.CreateAsync(dto, string.IsNullOrEmpty(key) ? null : key, CartCookie.Read(Request), ct);
        if (result.Receipt is { } receipt)
            return Ok(receipt);

        return result.ConflictCode is { } code
            ? Conflict(new { code, message = result.Error })
            : BadRequest(new { message = result.Error });
    }

    [HttpPut("{id:int}")]
    [RequestSizeLimit(128 * 1024)]
    public async Task<IActionResult> Update(int id, [FromBody] AdminOrderMutation dto, CancellationToken ct)
    {
        var result = await orders.UpdateAsync(id, dto, User.Identity?.Name ?? "Admin", ct);
        if (result.Order is { } order)
            return Ok(order);
        return MutationFailure(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await orders.ArchiveAsync(id, User.Identity?.Name ?? "Admin", ct);
        return result.Order is not null ? Ok(new { ok = true }) : MutationFailure(result);
    }

    private IActionResult MutationFailure(AdminOrderResult result)
    {
        if (result.NotFound)
            return NotFound();
        return result.Invalid ? BadRequest(new { message = result.Error }) : Conflict(new { message = result.Error });
    }
}
