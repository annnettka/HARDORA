using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Features.Carts;
using CompZona.Api.Models;
using CompZona.Api.Features.Notifications;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CompZona.Api.Features.Orders;

public sealed class CheckoutService(AppDbContext db, NotificationQueue notifications, CartService carts)
{
    private const string Unavailable = "Деякі товари більше недоступні. Оновіть кошик.";

    public async Task<CheckoutQuote?> QuoteAsync(QuoteOrderDto request, CancellationToken ct)
    {
        var quantities = GroupItems(request.Items);
        if (quantities is null)
            return null;

        var ids = quantities.Keys.ToArray();
        var products = await db.Products.AsNoTracking()
            .Where(product => ids.Contains(product.Id))
            .Select(product => new { product.Id, product.Stock, Price = product.SalePrice ?? product.Price })
            .ToListAsync(ct);
        if (products.Count != quantities.Count || products.Any(product =>
                !ProductPrice.IsValid(product.Price) || !ProductStock.Allows(product.Stock, quantities[product.Id])))
            return null;

        return CheckoutPricing.Price(products.Sum(product => product.Price * quantities[product.Id]), request.PromoCode);
    }

    public async Task<CheckoutResult> CreateAsync(CreateOrderDto request, string? key, Guid? cartId, CancellationToken ct)
    {
        var quantities = GroupItems(request.Items);
        if (quantities is null)
            return new(null, "Кількість товару перевищує дозволене значення.");
        if (!CheckoutFulfillmentRules.IsValid(request))
            return new(null, "Перевірте контактні дані, спосіб доставки та оплати.");

        var promo = CheckoutPricing.GetPromo(request);
        var fingerprint = key is null ? null : CheckoutPricing.Fingerprint(request, quantities, promo);
        if (key is not null && await FindByKeyAsync(key, ct) is { } prior)
            return Replay(prior, fingerprint);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        if (request.Fulfillment is not null)
            await carts.RemovePurchasedAsync(cartId, quantities, ct);
        var products = await ProductStock.LockAsync(db, quantities.Keys.ToArray(), ct);
        // An identical request can commit while this request is waiting for stock.
        if (key is not null && await FindByKeyAsync(key, ct) is { } committed)
            return Replay(committed, fingerprint);

        if (products.Count != quantities.Count || products.Values.Any(product =>
                !ProductPrice.IsValid(product.SalePrice ?? product.Price) ||
                !ProductStock.Allows(product.Stock, quantities[product.Id])))
            return new(null, Unavailable, "stock_unavailable");

        var quote = CheckoutPricing.Price(
            products.Values.Sum(product => (product.SalePrice ?? product.Price) * quantities[product.Id]), promo);
        if (request.Total is { } quoted && (quoted <= quote.Total - 0.005m || quoted >= quote.Total + 0.005m))
            return new(null, "Ціни змінилися. Оновіть кошик перед оформленням.", "quote_changed");

        var order = new Order
        {
            Customer = new CustomerInfo
            {
                Name = request.Customer.Name, Phone = request.Customer.Phone, Email = request.Customer.Email ?? ""
            },
            Delivery = CheckoutFulfillmentRules.ToDelivery(request, quote),
            IdempotencyKey = key,
            CheckoutFingerprint = fingerprint,
            CheckoutTotal = key is null ? null : quote.Total,
            Total = quote.Total
        };

        foreach (var (id, qty) in quantities)
        {
            var product = products[id];
            var stock = ProductStock.Quantity(product.Stock);
            order.Items.Add(new OrderItem
            {
                ProductId = id, Title = product.Title, Sku = product.Sku, Image = product.MainImage,
                Price = product.SalePrice ?? product.Price, Qty = qty, StockWasReserved = stock.HasValue
            });
            if (stock is { } available)
                ProductStock.SetQuantity(product, available - qty);
        }

        db.Orders.Add(order);
        notifications.Add(order);
        try
        {
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex) when (key is not null && ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Orders_IdempotencyKey" })
        {
            await transaction.RollbackAsync(ct);
            var existing = await FindByKeyAsync(key, ct);
            if (existing is null)
                throw;
            return Replay(existing, fingerprint);
        }

        return new(new(order.Id, quote.Total));
    }

    private static Dictionary<int, int>? GroupItems(List<CheckoutItem> items)
    {
        if (items.Any(item => item is null))
            return null;
        var quantities = items.GroupBy(item => item.ProductId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Qty));
        return quantities.Values.Any(qty => qty > ProductStock.MaxLineQuantity) ? null : quantities;
    }

    private Task<StoredReceipt?> FindByKeyAsync(string key, CancellationToken ct) =>
        db.Orders.AsNoTracking().Where(order => order.IdempotencyKey == key)
            .Select(order => new StoredReceipt(order.Id, order.CheckoutTotal, order.CheckoutFingerprint))
            .FirstOrDefaultAsync(ct);

    private static CheckoutResult Replay(StoredReceipt prior, string? fingerprint) =>
        prior.Total is { } total && prior.Fingerprint is not null &&
        string.Equals(prior.Fingerprint, fingerprint, StringComparison.Ordinal)
            ? new(new(prior.Id, total))
            : new(null, "Цей ключ вже використано для іншого замовлення.", "idempotency_conflict");

    private sealed record StoredReceipt(int Id, decimal? Total, string? Fingerprint);
}

public sealed record CheckoutReceipt(int Id, decimal Total);
public sealed record CheckoutResult(CheckoutReceipt? Receipt, string? Error = null, string? ConflictCode = null);
