namespace OnlineShopping.Shared.Events
{
    public record PedidoCriado(Guid PedidoId, Guid ClienteId, decimal ValorTotal);
    public record EstoqueReservado(Guid PedidoId);
    public record EstoqueInsuficiente(Guid PedidoId);
    public record PagamentoAprovado(Guid PedidoId);
    public record PagamentoRejeitado(Guid PedidoId);
}
