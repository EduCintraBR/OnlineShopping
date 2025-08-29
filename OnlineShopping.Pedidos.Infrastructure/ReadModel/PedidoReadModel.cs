using System.ComponentModel.DataAnnotations;

namespace OnlineShopping.Pedidos.Infrastructure.ReadModel;

// Entidade denormalizada para consultas rápidas.
public class PedidoReadModel
{
    [Key]
    public Guid Id { get; set; }
    public string ClienteId { get; set; } = string.Empty;
    public decimal ValorTotal { get; set; }
    public string Status { get; set; } = string.Empty; // Ex: "Criado", "Pago", "Cancelado"
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}