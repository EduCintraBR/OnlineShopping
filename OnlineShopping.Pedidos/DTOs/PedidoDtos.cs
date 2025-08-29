namespace OnlineShopping.Pedidos.API.DTOs
{
    // DTO para a criação de um pedido
    public record PedidoCreateDto(string ClienteId, decimal ValorTotal);

    // DTO para a ação de pagar um pedido
    public record PedidoPagarDto(decimal ValorPago);

    // DTO para a ação de cancelar um pedido
    public record PedidoCancelarDto(string Motivo);
}
