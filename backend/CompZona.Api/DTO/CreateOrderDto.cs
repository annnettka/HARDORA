using System.ComponentModel.DataAnnotations;

namespace CompZona.Api.DTO;

public sealed record CreateOrderDto(
    [Required] CheckoutCustomer Customer,
    [Required] CheckoutDelivery Delivery,
    [Required, MinLength(1), MaxLength(100)] List<CheckoutItem> Items,
    decimal? Total,
    [StringLength(64)] string? PromoCode,
    CheckoutFulfillment? Fulfillment = null);

public sealed record CheckoutFulfillment(
    [StringLength(24)] string DeliveryMode,
    [StringLength(24)] string PaymentMethod,
    CheckoutInstallment? Installment);

public sealed record CheckoutInstallment(
    [StringLength(24)] string Provider,
    [StringLength(24)] string Program,
    int Months);

public sealed record CheckoutCustomer(
    [Required, StringLength(200)] string Name,
    [Required, StringLength(64)] string Phone,
    [StringLength(254)] string? Email);

public sealed record CheckoutDelivery(
    [StringLength(200)] string? Service,
    [StringLength(200)] string? City,
    [StringLength(400)] string? Address,
    [StringLength(4000)] string? Comment);

public sealed record CheckoutItem(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 1000)] int Qty);

public sealed record QuoteOrderDto(
    [Required, MinLength(1), MaxLength(100)] List<CheckoutItem> Items,
    [StringLength(64)] string? PromoCode);
