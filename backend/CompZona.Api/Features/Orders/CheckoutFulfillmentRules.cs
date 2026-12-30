using System.Globalization;
using CompZona.Api.DTO;
using CompZona.Api.Models;

namespace CompZona.Api.Features.Orders;

internal static class CheckoutFulfillmentRules
{
    private static string? ServiceFor(string? mode) => mode switch
    {
        "pickup" => "Самовивіз",
        "nova_warehouse" => "Нова пошта — відділення",
        "nova_courier" => "Нова пошта — курʼєр",
        _ => null
    };

    private static string? PaymentLabel(string? method) => method switch
    {
        "card" => "Оплата карткою",
        "cashless" => "Безготівковий розрахунок",
        "cod" => "Післяплата",
        "credit" => "Кредит / оплата частинами",
        _ => null
    };

    public static bool IsValid(CreateOrderDto request)
    {
        if (request.Fulfillment is not { } fulfillment)
            return true; // Legacy clients provide bounded delivery text.
        if (ServiceFor(fulfillment.DeliveryMode) is null || PaymentLabel(fulfillment.PaymentMethod) is null ||
            request.Customer.Phone.Trim().Length < 6 ||
            (fulfillment.DeliveryMode != "pickup" &&
             (string.IsNullOrWhiteSpace(request.Delivery.City) || string.IsNullOrWhiteSpace(request.Delivery.Address))))
            return false;

        return fulfillment.PaymentMethod == "credit"
            ? fulfillment.Installment is { Provider: "monobank" or "privatbank" or "abank",
                Program: "installments" or "credit", Months: 3 }
            : fulfillment.Installment is null;
    }

    public static DeliveryInfo ToDelivery(CreateOrderDto request, CheckoutQuote quote)
    {
        var delivery = new DeliveryInfo
        {
            Service = request.Delivery.Service ?? CheckoutPricing.DefaultDeliveryService,
            City = request.Delivery.City ?? "",
            Address = request.Delivery.Address ?? "",
            Comment = request.Delivery.Comment ?? ""
        };
        if (request.Fulfillment is not { } fulfillment)
            return delivery;

        delivery.Service = ServiceFor(fulfillment.DeliveryMode)!;
        if (fulfillment.DeliveryMode == "pickup")
            delivery.Address = "Самовивіз";

        var fields = new List<string> { $"Спосіб оплати: {PaymentLabel(fulfillment.PaymentMethod)}" };
        if (fulfillment.Installment is { } installment)
        {
            fields.AddRange(["[CREDIT]", $"Провайдер: {installment.Provider}", $"Програма: {installment.Program}",
                $"Місяців: {installment.Months}",
                $"Платіж_в_місяць: {Math.Ceiling(quote.Total / installment.Months).ToString(CultureInfo.InvariantCulture)}",
                "[/CREDIT]"]);
        }
        if (quote.PromoApplied && request.PromoCode is { } promo)
            fields.Add($"Промокод: {promo.Trim().ToUpperInvariant()}");
        if (!string.IsNullOrWhiteSpace(delivery.Comment))
            fields.Add($"Коментар клієнта: {delivery.Comment.Trim()}");
        delivery.Comment = string.Join(" | ", fields);
        return delivery;
    }
}
