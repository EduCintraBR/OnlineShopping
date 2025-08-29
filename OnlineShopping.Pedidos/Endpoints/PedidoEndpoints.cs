using MediatR;
using OnlineShopping.Pedidos.API.DTOs;
using OnlineShopping.Pedidos.Application.UseCases.Pedidos.Commands;
using OnlineShopping.Pedidos.Application.UseCases.Pedidos.Queries;
using OnlineShopping.Shared.Application.Common;

namespace OnlineShopping.Pedidos.Api.Endpoints;

public static class PedidosEndpoints
{
    public static IEndpointRouteBuilder MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/pedidos").WithTags("Pedidos").WithOpenApi();

        // POST /pedidos -> Despacha o CreatePedidoCommand
        group.MapPost("/", async (PedidoCreateDto dto, IMediator mediator) =>
        {
            // O endpoint agora é um mero despachante. A validação pode ser movida
            // para um pipeline behavior do MediatR para ficar ainda mais limpo.
            var command = new CreatePedidoCommand(dto.ClienteId, dto.ValorTotal);

            var result = await mediator.Send(command);

            return result.IsSuccess
                ? Results.Created($"/pedidos/{result.Value}", result)
                : Results.BadRequest(result); // Ajustar conforme o tipo de erro
        })
        .WithName("CriarPedido");

        // GET / pedidos /{ id} -> Despacha a GetPedidoByIdQuery
        group.MapGet("/{id:guid}", async (Guid id, IMediator mediator) =>
        {
            var query = new GetPedidoByIdQuery(id);

            // O mediator.Send agora retorna um Result<PedidoDto?>
            var result = await mediator.Send(query);

            return result.IsSuccess && result.Value is not null
                ? Results.Ok(result)
                : Results.NotFound(result);
        })
        .WithName("ObterPedidoPorId")
        // Atualize os tipos de Produces para refletir o DTO
        .Produces<Result<PedidoDto>>()
        .Produces<Result<PedidoDto>>(StatusCodes.Status404NotFound);

        // Outros endpoints (Pagar, Cancelar) seguiriam o mesmo padrão,
        // criando seus próprios Comandos e Handlers.

        return app;
    }
}