namespace CompZona.Api.Features.Carts;

internal static class CartCookie
{
    public const string Name = "cartId";

    public static Guid? Read(HttpRequest request) =>
        Guid.TryParse(request.Cookies[Name], out var id) ? id : null;
}
