using System;
using System.Collections.Generic;
using CompZona.Api.Models;

namespace CompZona.Api.DTO
{
    public record OrderItemDto(
        int ProductId,
        string Title,
        string? Sku,
        string? Image,
        decimal Price,
        int Qty
    );

    public record OrderDto(
        int Id,
        CustomerInfo Customer,
        DeliveryInfo Delivery,
        IEnumerable<OrderItemDto> Items,
        decimal Total,
        string Status,
        DateTime Date,
        Guid Version
    );
}
