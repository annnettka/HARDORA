using System;
using System.Collections.Generic;

namespace CompZona.Api.Models
{
    public class Order
    {
        public int Id { get; set; }

        public CustomerInfo Customer { get; set; } = new();
        public DeliveryInfo Delivery { get; set; } = new();

        public List<OrderItem> Items { get; set; } = new();

        public decimal Total { get; set; }
        public string Status { get; set; } = "new";
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public string? IdempotencyKey { get; set; }
        public string? CheckoutFingerprint { get; set; }
        public decimal? CheckoutTotal { get; set; }
        public Guid Version { get; set; } = Guid.NewGuid();
        public bool Archived { get; set; }
    }

    public class CustomerInfo
    {
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public class DeliveryInfo
    {
        public string Service { get; set; } = "Нова Пошта";
        public string City { get; set; } = "";
        public string Address { get; set; } = "";
        public string Tracking { get; set; } = "";
        public string Comment { get; set; } = "";
    }
}
