namespace CompZona.Api.DTO
{
    public class OrderUpdateDto
    {
        public CustomerInfo? Customer { get; set; }
        public DeliveryInfo? Delivery { get; set; }
        public List<OrderItem>? Items { get; set; }
        public decimal? Total { get; set; }
        public string? Status { get; set; }

        // 🟣 анти-рейс
        public byte[]? RowVersion { get; set; }
    }
}
