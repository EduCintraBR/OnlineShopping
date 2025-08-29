namespace OnlineShopping.Pedidos.Domain.Aggregates
{
    public class StoredEvent
    {
        public Guid Id { get; set; }
        public Guid AggregateId { get; set; }
        public string EventType { get; set; }
        public string Data { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
