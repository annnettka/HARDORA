using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using CompZona.Api.DTO;

namespace CompZona.Api.Features.Orders;

internal static class CheckoutPricing
{
    private const string PromoCode = "COMPZONA7";
    private const decimal DiscountRate = 0.07m;
    public const string DefaultDeliveryService = "Нова Пошта";

    public static CheckoutQuote Price(decimal subtotal, string? promo)
    {
        var applied = string.Equals(promo?.Trim(), PromoCode, StringComparison.OrdinalIgnoreCase);
        var discount = applied ? Math.Round(subtotal * DiscountRate, MidpointRounding.AwayFromZero) : 0m;
        return new(subtotal, discount, Math.Max(0m, subtotal - discount), applied, applied ? DiscountRate * 100 : 0);
    }

    public static string? GetPromo(CreateOrderDto request)
    {
        if (request.PromoCode is not null)
            return request.PromoCode.Trim().ToUpperInvariant();
        if (request.Fulfillment is not null)
            return null;

        // Older storefronts included their coupon in the structured delivery comment.
        var fields = (request.Delivery.Comment ?? "").Split(" | Коментар клієнта: ", 2, StringSplitOptions.None)[0];
        return fields.Split(" | ").Contains("Промокод: " + PromoCode, StringComparer.Ordinal) ? PromoCode : null;
    }

    public static string Fingerprint(CreateOrderDto request, IReadOnlyDictionary<int, int> quantities, string? promo)
    {
        var data = JsonSerializer.SerializeToUtf8Bytes(new
        {
            request.Customer.Name,
            request.Customer.Phone,
            Email = request.Customer.Email ?? "",
            Service = request.Delivery.Service ?? DefaultDeliveryService,
            City = request.Delivery.City ?? "",
            Address = request.Delivery.Address ?? "",
            Comment = request.Delivery.Comment ?? "",
            Items = quantities.OrderBy(pair => pair.Key).Select(pair => new { Id = pair.Key, Qty = pair.Value }),
            Promo = promo,
            request.Fulfillment,
            Quote = request.Total?.ToString("G29", CultureInfo.InvariantCulture)
        });
        return Convert.ToHexString(SHA256.HashData(data));
    }
}

public sealed record CheckoutQuote(decimal Subtotal, decimal Discount, decimal Total, bool PromoApplied, decimal DiscountPercent);
