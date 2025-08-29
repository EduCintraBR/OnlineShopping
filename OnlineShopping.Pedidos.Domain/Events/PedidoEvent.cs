namespace OnlineShopping.Pedidos.Domain.Events
{
    public abstract class PedidoEvent
    {
        public Guid AggregateId { get; protected set; }
        public DateTime OccurredAt { get; protected set; }

        protected PedidoEvent(Guid aggregateId)
        {
            AggregateId = aggregateId;
            OccurredAt = DateTime.UtcNow;
        }
    }
}
