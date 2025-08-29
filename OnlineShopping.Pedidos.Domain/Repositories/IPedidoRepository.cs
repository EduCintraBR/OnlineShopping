using OnlineShopping.Pedidos.Domain.Aggregates;

namespace OnlineShopping.Pedidos.Domain.Repositories
{
    public interface IPedidoRepository
    {
        Task<Pedido?> GetByIdAsync(Guid id);
        Task SaveAsync(Pedido pedido);
        Task<IEnumerable<StoredEvent>> GetEventsByAggregateIdAsync(Guid aggregateId);
    }
}
