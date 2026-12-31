using System.ComponentModel.DataAnnotations;
using Hardora.Api.Models;

namespace Hardora.Api.DTO;

public sealed record AdminOrderMutation(
    [Required, StringLength(24)] string Status,
    Guid? Version,
    CustomerInfo? Customer,
    DeliveryInfo? Delivery,
    [MaxLength(100)] List<OrderItemDto>? Items,
    decimal? Total);
