using FluentValidation;
using MediatR;
using OnlineShopping.Pedidos.Domain.Aggregates;
using OnlineShopping.Pedidos.Domain.Repositories;
using OnlineShopping.Shared.Application.Common;

namespace OnlineShopping.Pedidos.Application.UseCases.Pedidos.Commands;

// O Comando: representa a intenção de criar um pedido.
// IRequest<Result<Guid>> significa que ele retorna um Result cujo valor de sucesso é um Guid.
public record CreatePedidoCommand(string ClienteId, decimal ValorTotal) : IRequest<Result<Guid>>;

// O Validador: valida o objeto de comando.
public class CreatePedidoCommandValidator : AbstractValidator<CreatePedidoCommand>
{
    public CreatePedidoCommandValidator()
    {
        RuleFor(x => x.ClienteId).NotEmpty();
        RuleFor(x => x.ValorTotal).GreaterThan(0);
    }
}

// O Handler: contém a lógica de negócio para processar o comando.
public class CreatePedidoCommandHandler : IRequestHandler<CreatePedidoCommand, Result<Guid>>
{
    private readonly IPedidoRepository _pedidoRepository;

    public CreatePedidoCommandHandler(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<Result<Guid>> Handle(CreatePedidoCommand request, CancellationToken cancellationToken)
    {
        // A lógica de negócio do domínio é invocada aqui.
        var pedido = new Pedido(request.ClienteId, request.ValorTotal);

        // O repositório event-sourced persiste os eventos gerados.
        await _pedidoRepository.SaveAsync(pedido);

        // Retorna o ID do novo agregado em caso de sucesso.
        return Result<Guid>.Success(pedido.Id);
    }
}