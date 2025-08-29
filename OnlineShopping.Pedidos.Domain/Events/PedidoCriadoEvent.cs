namespace OnlineShopping.Pedidos.Domain.Events
{
    public class PedidoCriadoEvent : PedidoEvent
    {
        public string ClienteId { get; private set; }
        public decimal ValorTotal { get; private set; }

        public PedidoCriadoEvent(Guid aggregateId, string clienteId, decimal valorTotal)
            : base(aggregateId)
        {
            ClienteId = clienteId;
            ValorTotal = valorTotal;
        }
    }
}
