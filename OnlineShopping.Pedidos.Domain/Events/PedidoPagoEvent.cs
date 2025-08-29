namespace OnlineShopping.Pedidos.Domain.Events
{
    public class PedidoPagoEvent : PedidoEvent
    {
        public decimal ValorPago { get; private set; }

        public PedidoPagoEvent(Guid aggregateId, decimal valorPago)
            : base(aggregateId)
        {
            ValorPago = valorPago;
        }
    }
}
