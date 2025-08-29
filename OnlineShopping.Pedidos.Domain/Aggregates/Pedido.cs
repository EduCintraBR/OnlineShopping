using OnlineShopping.Pedidos.Domain.Events;

namespace OnlineShopping.Pedidos.Domain.Aggregates
{
    public class Pedido
    {
        private readonly List<PedidoEvent> _uncommittedEvents = new();

        // Propriedades do agregado
        public Guid Id { get; private set; }
        public string ClienteId { get; private set; } = string.Empty;
        public decimal ValorTotal { get; private set; }
        public bool Pago { get; private set; }
        public bool Cancelado { get; private set; }

        // Construtor para reconstrução do agregado a partir de eventos
        public Pedido() { }

        // Construtor para criação de um novo pedido
        public Pedido(string clienteId, decimal valorTotal)
        {
            Apply(new PedidoCriadoEvent(Guid.NewGuid(), clienteId, valorTotal));
        }

        // Métodos de domínio
        public void Pagar(decimal valorPago)
        {
            if (Cancelado) throw new InvalidOperationException("Pedido já cancelado.");
            if (Pago) throw new InvalidOperationException("Pedido já pago.");

            Apply(new PedidoPagoEvent(Id, valorPago));
        }

        public void Cancelar(string motivo)
        {
            if (Pago) throw new InvalidOperationException("Pedido já pago, não pode cancelar.");
            if (Cancelado) throw new InvalidOperationException("Pedido já cancelado.");

            Apply(new PedidoCanceladoEvent(Id, motivo));
        }

        // Método que aplica o evento e adiciona à lista de eventos não comitados
        private void Apply(PedidoEvent @event)
        {
            When(@event);
            _uncommittedEvents.Add(@event);
        }

        // Atualiza o estado do agregado de acordo com o evento
        public void When(PedidoEvent @event)
        {
            switch (@event)
            {
                case PedidoCriadoEvent e:
                    Id = e.AggregateId;
                    ClienteId = e.ClienteId;
                    ValorTotal = e.ValorTotal;
                    Pago = false;
                    Cancelado = false;
                    break;

                case PedidoPagoEvent _:
                    Pago = true;
                    break;

                case PedidoCanceladoEvent _:
                    Cancelado = true;
                    break;
            }
        }

        // Para reconstruir o agregado a partir de uma lista de eventos
        public void Reconstituir(IEnumerable<PedidoEvent> eventos)
        {
            foreach (var e in eventos)
            {
                When(e);
            }
        }

        // Eventos que ainda não foram persistidos
        public IReadOnlyCollection<PedidoEvent> GetUncommittedEvents() => _uncommittedEvents.AsReadOnly();

        // Limpa eventos não persistidos (depois de salvar no EventStore)
        public void ClearUncommittedEvents() => _uncommittedEvents.Clear();
    }
}
