using CompZona.Api.Data;
using CompZona.Api.DTO;
using CompZona.Api.Features.Catalog;
using CompZona.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CompZona.Api.Features.Carts;

public sealed class CartService(AppDbContext db)
{
    private const int MaxLines = 100;
    private const string Unavailable = "Деякі товари більше недоступні.";

    public async Task<CartResult> GetAsync(Guid? cartId, CancellationToken ct)
    {
        var cart = await FindAsync(cartId, ct);
        if (cart is not null)
            return new(await SnapshotAsync(cart, ct));

        return new(new CartVm(Guid.Empty, [], 0));
    }

    internal async Task RemovePurchasedAsync(Guid? cartId, IReadOnlyDictionary<int, int> quantities, CancellationToken ct)
    {
        var cart = await LockAsync(cartId, ct);
        if (cart is null)
            return;

        var remaining = new Dictionary<int, int>(quantities);
        foreach (var item in cart.Items.OrderBy(item => item.Id).ToArray())
        {
            var ordered = remaining.GetValueOrDefault(item.ProductId);
            if (ordered <= 0)
                continue;
            if (ordered >= item.Qty)
            {
                cart.Items.Remove(item);
                remaining[item.ProductId] = ordered - item.Qty;
            }
            else
            {
                item.Qty -= ordered;
                remaining[item.ProductId] = 0;
            }
        }
        cart.UpdatedAt = DateTime.UtcNow;
    }

    public async Task<CartResult> AddAsync(Guid? cartId, List<AddToCartDto> items, bool configuration, CancellationToken ct)
    {
        if (items.Count is 0 or > MaxLines ||
            items.Any(item => item is null || item.ProductId <= 0 || item.Qty is < 1 or > ProductStock.MaxLineQuantity))
            return CartResult.Invalid;

        var quantities = items.GroupBy(item => item.ProductId)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Qty));
        var ids = quantities.Keys.ToArray();

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var cart = await LockAsync(cartId, ct);
        var products = await db.Products.AsNoTracking().Where(product => ids.Contains(product.Id))
            .ToDictionaryAsync(product => product.Id, ct);
        if (products.Count != ids.Length)
            return new(null, Error: "Товар не знайдено.", Code: "not_found");
        if (configuration && BuildCompatibility.Validate(items, products) is { } issue)
            return new(null, Error: issue, Code: "invalid_configuration");

        var isNew = cart is null;
        cart ??= new Cart();
        var existingItems = cart.Items.GroupBy(item => item.ProductId).ToDictionary(group => group.Key, group => group.First());
        foreach (var (id, qty) in quantities)
        {
            var existing = existingItems.GetValueOrDefault(id);
            var previous = cart.Items.Where(item => item.ProductId == id).Sum(item => (long)item.Qty);
            var next = previous + qty;
            if (next > ProductStock.MaxLineQuantity || (existing is null && cart.Items.Count >= MaxLines))
                return CartResult.Invalid;

            var product = products[id];
            var price = product.SalePrice ?? product.Price;
            if (!ProductStock.Allows(product.Stock, (int)next) || !ProductPrice.IsValid(price))
                return new(null, Error: Unavailable, Code: "stock_unavailable");

            if (existing is not null)
                existing.Qty += qty;
            else
                cart.Items.Add(new()
                {
                    ProductId = id, Title = Limit(product.Title, 400)!, Sku = Limit(product.Sku, 120),
                    Image = product.MainImage, Price = price, Qty = (int)next
                });
        }

        if (isNew)
            db.Carts.Add(cart);
        await SaveAsync(cart, ct);
        await transaction.CommitAsync(ct);
        return new(await SnapshotAsync(cart, ct), isNew ? cart.Id : null);
    }

    public async Task<CartResult> SetQuantityAsync(Guid? cartId, SetQtyDto request, CancellationToken ct)
    {
        if (request.ItemId <= 0 || request.Qty is < 0 or > ProductStock.MaxLineQuantity)
            return CartResult.Invalid;

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var cart = await LockAsync(cartId, ct);
        var item = cart?.Items.FirstOrDefault(row => row.Id == request.ItemId);
        if (cart is null || item is null)
            return new(null, Error: "Товар у кошику не знайдено.", Code: "not_found");

        if (request.Qty > item.Qty)
        {
            var product = await db.Products.AsNoTracking().Where(p => p.Id == item.ProductId)
                .Select(p => new { p.Stock, Price = p.SalePrice ?? p.Price }).FirstOrDefaultAsync(ct);
            var otherQuantity = cart.Items.Where(row => row.Id != item.Id && row.ProductId == item.ProductId)
                .Sum(row => (long)row.Qty);
            var nextQuantity = otherQuantity + request.Qty;
            if (nextQuantity > ProductStock.MaxLineQuantity || product is null ||
                !ProductStock.Allows(product.Stock, (int)nextQuantity) || !ProductPrice.IsValid(product.Price))
                return new(null, Error: Unavailable, Code: "stock_unavailable");
        }

        if (request.Qty == 0)
            cart.Items.Remove(item);
        else
            item.Qty = request.Qty;

        await SaveAsync(cart, ct);
        await transaction.CommitAsync(ct);
        return new(await SnapshotAsync(cart, ct));
    }

    public async Task<CartResult> RemoveAsync(Guid? cartId, int itemId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var cart = await LockAsync(cartId, ct);
        if (cart is null)
            return new(new CartVm(Guid.Empty, [], 0));

        var item = cart.Items.FirstOrDefault(row => row.Id == itemId);
        if (item is not null)
        {
            cart.Items.Remove(item);
            await SaveAsync(cart, ct);
        }
        await transaction.CommitAsync(ct);
        return new(await SnapshotAsync(cart, ct));
    }

    public async Task ClearAsync(Guid? cartId, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var cart = await LockAsync(cartId, ct);
        if (cart is not null && cart.Items.Count > 0)
        {
            cart.Items.Clear();
            await SaveAsync(cart, ct);
        }
        await transaction.CommitAsync(ct);
    }

    private Task<Cart?> FindAsync(Guid? id, CancellationToken ct) => id is { } value
        ? db.Carts.Include(cart => cart.Items).FirstOrDefaultAsync(cart => cart.Id == value, ct)
        : Task.FromResult<Cart?>(null);

    private async Task<Cart?> LockAsync(Guid? id, CancellationToken ct)
    {
        if (id is not { } value)
            return null;
        await db.Database.ExecuteSqlInterpolatedAsync($"""SELECT 1 FROM "Carts" WHERE "Id" = {value} FOR UPDATE""", ct);
        return await FindAsync(id, ct);
    }

    private async Task<CartVm> SnapshotAsync(Cart cart, CancellationToken ct)
    {
        var ids = cart.Items.Select(item => item.ProductId).Distinct().ToArray();
        var prices = await db.Products.AsNoTracking().Where(product => ids.Contains(product.Id))
            .Select(product => new { product.Id, Price = product.SalePrice ?? product.Price })
            .ToDictionaryAsync(product => product.Id, product => product.Price, ct);
        var items = cart.Items.OrderBy(item => item.Id).Select(item => new CartItemVm(
            item.Id, item.ProductId, item.Title, item.Sku, item.Image, prices.GetValueOrDefault(item.ProductId, item.Price), item.Qty)).ToList();
        return new(cart.Id, items, items.Sum(item => item.Price * item.Qty));
    }

    private Task<int> SaveAsync(Cart cart, CancellationToken ct)
    {
        cart.UpdatedAt = DateTime.UtcNow;
        return db.SaveChangesAsync(ct);
    }

    private static string? Limit(string? value, int max) => value is null ? null : value[..Math.Min(value.Length, max)];
}

public sealed record CartResult(CartVm? Cart, Guid? NewCookie = null, string? Error = null, string? Code = null)
{
    public static CartResult Invalid { get; } = new(null, Error: "Недопустима кількість або склад кошика.", Code: "invalid_cart");
}
