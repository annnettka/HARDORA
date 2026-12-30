using System;

namespace CompZona.Api.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }
        public string Title { get; set; } = "";
        public string? Sku { get; set; }
        public string? Image { get; set; }

        public decimal Price { get; set; }
        public int Qty { get; set; }
        public bool StockWasReserved { get; set; }
    }
}
