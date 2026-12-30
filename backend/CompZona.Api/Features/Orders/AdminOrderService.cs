using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Orders;

public sealed class AdminOrderService(AppDbContext db)
{
    private IQueryable<Order> Visible => db.Orders.Where(order => !order.Archived);

    public async Task<OrderPage> ListAsync(string? query, string? status, int page, int pageSize, bool includeCounts,
        CancellationToken ct)
    {
        var orders = Visible.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLowerInvariant();
            orders = orders.Where(order => order.Customer.Name.ToLower().Contains(term) || order.Customer.Phone.Contains(term));
        }

        Dictionary<string, int>? counts = null;
        int? total = null;
        if (includeCounts)
        {
            counts = await orders.GroupBy(order => order.Status)
                .Select(group => new { Status = group.Key, Count = group.Count() })
                .ToDictionaryAsync(group => group.Status, group => group.Count, ct);
            var all = counts.Values.Sum();
            total = string.IsNullOrWhiteSpace(status) ? all : counts.GetValueOrDefault(status);
            counts["all"] = all;
            page = Math.Min(page, Math.Max(1, (int)Math.Ceiling(total.Value / (double)pageSize)));
        }
        if (!string.IsNullOrWhiteSpace(status))
            orders = orders.Where(order => order.Status == status);

        var pageOfOrders = await orders.Include(order => order.Items)
            .OrderByDescending(order => order.Date).ThenByDescending(order => order.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new(pageOfOrders.Select(ToDto).ToList(), total, page, pageSize, counts);
    }

    public async Task<OrderDto?> GetAsync(int id, CancellationToken ct)
    {
        var order = await Visible.AsNoTracking().Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id, ct);
        return order is null ? null : ToDto(order);
    }

    public async Task<AdminOrderResult> UpdateAsync(int id, AdminOrderMutation request, string actor, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var order = await LockAsync(id, ct);
        if (order is null)
            return AdminOrderResult.Missing;

        if (request.Version is { } version && version != order.Version)
            return new(null, "Замовлення вже змінено. Оновіть його перед повторною спробою.");

        if (!CanTransition(order.Status, request.Status))
            return new(null, "Недопустима зміна статусу замовлення.");

        if (!MatchesOrder(request, order))
            return new(null, "Склад, вартість та контактні дані оформленого замовлення захищено.", Invalid: true);

        if (order.Status != request.Status && (request.Status == "cancelled" || order.Status == "cancelled"))
        {
            var reserved = order.Items.Where(item => item.StockWasReserved)
                .GroupBy(item => item.ProductId).ToDictionary(group => group.Key, group => group.Sum(item => item.Qty));
            if (reserved.Count > 0 && !await AdjustReservationAsync(reserved, request.Status == "cancelled", ct))
                return new(null, "Не вдалося оновити залишки товарів для цього замовлення.");
        }

        RecordChange(order, request.Status, actor, archived: false);
        order.Status = request.Status;
        if (request.Delivery is { } delivery)
            order.Delivery.Tracking = delivery.Tracking.Trim();
        order.Version = Guid.NewGuid();
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new(ToDto(order));
    }

    public async Task<AdminOrderResult> ArchiveAsync(int id, string actor, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var order = await LockAsync(id, ct);
        if (order is null)
            return AdminOrderResult.Missing;
        if (order.Status is not ("cancelled" or "done"))
            return new(null, "Спочатку завершіть або скасуйте замовлення.");

        RecordChange(order, order.Status, actor, archived: true);
        order.Archived = true;
        order.Version = Guid.NewGuid();
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return new(ToDto(order));
    }

    private void RecordChange(Order order, string status, string actor, bool archived) =>
        db.Set<OrderChange>().Add(new()
        {
            OrderId = order.Id, PreviousStatus = order.Status, Status = status,
            Actor = actor, Archived = archived
        });

    private async Task<Order?> LockAsync(int id, CancellationToken ct)
    {
        await db.Database.ExecuteSqlInterpolatedAsync($"""SELECT 1 FROM "Orders" WHERE "Id" = {id} FOR UPDATE""", ct);
        return await Visible.Include(order => order.Items).FirstOrDefaultAsync(order => order.Id == id, ct);
    }

    private async Task<bool> AdjustReservationAsync(Dictionary<int, int> reserved, bool release, CancellationToken ct)
    {
        var products = await ProductStock.LockAsync(db, reserved.Keys.ToArray(), ct);
        foreach (var (id, qty) in reserved)
        {
            if (!products.TryGetValue(id, out var product))
            {
                if (release)
                    continue; // A deleted SKU has no inventory to restore.
                return false;
            }

            if (ProductStock.Quantity(product.Stock) is not { } available)
                return false; // A stock-mode change requires operator reconciliation.
            var next = release ? (long)available + qty : (long)available - qty;
            if (next is < 0 or > int.MaxValue)
                return false;
            ProductStock.SetQuantity(product, (int)next);
        }
        return true;
    }

    private static bool CanTransition(string current, string next) => (current, next) switch
    {
        ("new", "processing" or "cancelled") => true,
        ("processing", "shipped" or "cancelled") => true,
        ("shipped", "done" or "cancelled") => true,
        ("cancelled", "new") => true,
        _ => current == next && current is "new" or "processing" or "shipped" or "done" or "cancelled"
    };

    private static bool MatchesOrder(AdminOrderMutation request, Order order) =>
        (request.Total is null || request.Total == order.Total) &&
        (request.Customer is not { } customer || (customer.Name, customer.Phone, customer.Email) ==
            (order.Customer.Name, order.Customer.Phone, order.Customer.Email)) &&
        (request.Delivery is not { } delivery ||
            (delivery.Tracking is { Length: <= 120 } &&
             (delivery.Service, delivery.City, delivery.Address, delivery.Comment) ==
             (order.Delivery.Service, order.Delivery.City, order.Delivery.Address, order.Delivery.Comment))) &&
        (request.Items is null || request.Items.Count == order.Items.Count &&
            request.Items.OrderBy(item => item?.ProductId).ThenBy(item => item?.Title)
                .SequenceEqual(order.Items.Select(ToItem).OrderBy(item => item.ProductId).ThenBy(item => item.Title)));

    private static OrderItemDto ToItem(OrderItem item) =>
        new(item.ProductId, item.Title, item.Sku, item.Image, item.Price, item.Qty);

    private static OrderDto ToDto(Order order) =>
        new(order.Id, order.Customer, order.Delivery, order.Items.Select(ToItem), order.Total,
            order.Status, order.Date, order.Version);
}

public sealed record OrderPage(IReadOnlyList<OrderDto> Items, int? Total, int Page, int PageSize, Dictionary<string, int>? Counts);

public sealed record AdminOrderResult(OrderDto? Order, string? Error = null, bool NotFound = false, bool Invalid = false)
{
    public static AdminOrderResult Missing { get; } = new(null, NotFound: true);
}
