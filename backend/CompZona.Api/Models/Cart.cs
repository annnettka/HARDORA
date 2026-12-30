using System;
using System.Collections.Generic;

namespace CompZona.Api.Models
{
    public class Cart
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Якщо колись додаси авторизацію
        public string? UserId { get; set; }

        public List<CartItem> Items { get; set; } = new();
    }

    public class CartItem
    {
        public int Id { get; set; }

        public Guid CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int ProductId { get; set; }
        public string Title { get; set; } = "";
        public string? Sku { get; set; }
        public string? Image { get; set; }

        // ціна фіксується на момент додавання
        public decimal Price { get; set; }

        public int Qty { get; set; }
    }
}
