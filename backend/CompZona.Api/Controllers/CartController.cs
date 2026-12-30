using CompZona.Api.DTO;
using CompZona.Api.Features.Carts;
using CompZona.Api.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CompZona.Api.Controllers;

[ApiController]
[Route("api/cart")]
[EnableRateLimiting(ApiLimits.Cart)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CartController(CartService carts) : ControllerBase
{
    private Guid? CartId => CartCookie.Read(Request);

    [HttpGet]
    public async Task<IActionResult> GetCart(CancellationToken ct) => Respond(await carts.GetAsync(CartId, ct));

    [HttpPost("add")]
    [RequestSizeLimit(16 * 1024)]
    public async Task<IActionResult> Add([FromBody] AddToCartDto request, CancellationToken ct) =>
        Respond(await carts.AddAsync(CartId, [request], false, ct));

    [HttpPost("add-items")]
    [RequestSizeLimit(16 * 1024)]
    public async Task<IActionResult> AddItems([FromBody] List<AddToCartDto> items, CancellationToken ct) =>
        Respond(await carts.AddAsync(CartId, items, false, ct));

    [HttpPost("add-configuration")]
    [RequestSizeLimit(16 * 1024)]
    public async Task<IActionResult> AddConfiguration([FromBody] List<AddToCartDto> items, CancellationToken ct) =>
        Respond(await carts.AddAsync(CartId, items, true, ct));

    [HttpPost("set-qty")]
    [RequestSizeLimit(16 * 1024)]
    public async Task<IActionResult> SetQuantity([FromBody] SetQtyDto request, CancellationToken ct) =>
        Respond(await carts.SetQuantityAsync(CartId, request, ct));

    [HttpDelete("item/{itemId:int}")]
    public async Task<IActionResult> Remove(int itemId, CancellationToken ct) => Respond(await carts.RemoveAsync(CartId, itemId, ct));

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken ct)
    {
        await carts.ClearAsync(CartId, ct);
        return Ok(new { ok = true });
    }

    private IActionResult Respond(CartResult result)
    {
        if (result.NewCookie is { } id)
            Response.Cookies.Append(CartCookie.Name, id.ToString(), new()
            {
                HttpOnly = true, Secure = Request.IsHttps, SameSite = SameSiteMode.Lax,
                MaxAge = TimeSpan.FromDays(30), IsEssential = true
            });

        if (result.Cart is { } cart)
            return Ok(cart);
        var error = new { message = result.Error, code = result.Code };
        return result.Code switch
        {
            "not_found" => NotFound(error),
            "stock_unavailable" => Conflict(error),
            _ => BadRequest(error)
        };
    }
}
