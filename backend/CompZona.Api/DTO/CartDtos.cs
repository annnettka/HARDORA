using System;
using System.Collections.Generic;

namespace CompZona.Api.DTO
{
    // Те, що повертаємо на фронт
    public record CartVm(Guid Id, IEnumerable<CartItemVm> Items, decimal Subtotal);

    public record CartItemVm(
        int Id,
        int ProductId,
        string Title,
        string? Sku,
        string? Image,
        decimal Price,
        int Qty
    );

    // Те, що приходить з фронта
    public record AddToCartDto(int ProductId, int Qty = 1);
    public record SetQtyDto(int ItemId, int Qty);
}
