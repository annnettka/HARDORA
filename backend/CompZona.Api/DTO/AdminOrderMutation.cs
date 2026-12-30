using System.ComponentModel.DataAnnotations;
using CompZona.Api.Models;

namespace CompZona.Api.DTO;

public sealed record AdminOrderMutation(
    [Required, StringLength(24)] string Status,
    Guid? Version,
    CustomerInfo? Customer,
    DeliveryInfo? Delivery,
    [MaxLength(100)] List<OrderItemDto>? Items,
    decimal? Total);
