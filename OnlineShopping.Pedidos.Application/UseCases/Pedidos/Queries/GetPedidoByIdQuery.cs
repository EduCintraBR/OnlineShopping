using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Infrastructure.ReadModel;
using OnlineShopping.Shared.Application.Common;

namespace OnlineShopping.Pedidos.Application.UseCases.Pedidos.Queries;

// ATUALIZAÇÃO: A query agora retorna um Result<PedidoDto?>
public record GetPedidoByIdQuery(Guid Id) : IRequest<Result<PedidoDto?>>;

// O Handler agora mapeia PedidoReadModel -> PedidoDto
public class GetPedidoByIdQueryHandler : IRequestHandler<GetPedidoByIdQuery, Result<PedidoDto?>>
{
    private readonly PedidosReadDbContext _readDbContext;

    public GetPedidoByIdQueryHandler(PedidosReadDbContext readDbContext)
    {
        _readDbContext = readDbContext;
    }

    public async Task<Result<PedidoDto?>> Handle(GetPedidoByIdQuery request, CancellationToken cancellationToken)
    {
        // O handler, na camada de Aplicação, é o único lugar que tem permissão
        // para "ver" o PedidosReadDbContext da Infraestrutura.

        // Usamos .Select() para que o mapeamento (projeção) seja feito
        // diretamente no banco de dados, o que é muito eficiente.
        var pedidoDto = await _readDbContext.Pedidos
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new PedidoDto // <-- A MÁGICA ACONTECE AQUI
            {
                Id = p.Id,
                ClienteId = p.ClienteId,
                ValorTotal = p.ValorTotal,
                Status = p.Status,
                DataCriacao = p.DataCriacao,
                DataAtualizacao = p.DataAtualizacao
            })
            .FirstOrDefaultAsync(cancellationToken);

        return pedidoDto is not null
            ? Result<PedidoDto?>.Success(pedidoDto)
            : Result<PedidoDto?>.Failure("Pedido não encontrado.");
    }
}