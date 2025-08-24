namespace OnlineShopping.Pedidos.Infrastructure
{
    public class EventRecord
    {
        public Guid Id { get; set; }
        public Guid AggregateId { get; set; }
        public string Type { get; set; }
        public string Data { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
