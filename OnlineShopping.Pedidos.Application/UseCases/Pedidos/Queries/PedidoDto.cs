namespace OnlineShopping.Pedidos.Application.UseCases.Pedidos.Queries
{
    /// <summary>
    /// DTO que representa os dados de um pedido para fins de consulta.
    /// Este é o contrato de retorno da camada de Aplicação para a camada de API.
    /// </summary>
    public record PedidoDto
    {
        public Guid Id { get; init; }
        public string ClienteId { get; init; } = string.Empty;
        public decimal ValorTotal { get; init; }
        public string Status { get; init; } = string.Empty;
        public DateTime DataCriacao { get; init; }
        public DateTime? DataAtualizacao { get; init; }
    }
}
