namespace OnlineShopping.Pedidos.Domain.Events
{
    public class PedidoCanceladoEvent : PedidoEvent
    {
        public string Motivo { get; private set; }

        public PedidoCanceladoEvent(Guid aggregateId, string motivo)
            : base(aggregateId)
        {
            Motivo = motivo;
        }
    }
}
