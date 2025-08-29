using FluentValidation;
using OnlineShopping.Pedidos.API.DTOs;

namespace OnlineShopping.Pedidos.API.Validation
{
    public class PedidoCreateValidator : AbstractValidator<PedidoCreateDto>
    {
        public PedidoCreateValidator()
        {
            RuleFor(x => x.ClienteId).NotEmpty().WithMessage("O ID do cliente é obrigatório.");
            RuleFor(x => x.ValorTotal).GreaterThan(0).WithMessage("O valor total deve ser maior que zero.");
        }
    }

    public class PedidoPagarValidator : AbstractValidator<PedidoPagarDto>
    {
        public PedidoPagarValidator()
        {
            RuleFor(x => x.ValorPago).GreaterThan(0).WithMessage("O valor pago deve ser maior que zero.");
        }
    }

    public class PedidoCancelarValidator : AbstractValidator<PedidoCancelarDto>
    {
        public PedidoCancelarValidator()
        {
            RuleFor(x => x.Motivo).NotEmpty().WithMessage("O motivo do cancelamento é obrigatório.");
        }
    }
}
