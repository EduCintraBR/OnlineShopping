using Microsoft.EntityFrameworkCore;
using OnlineShopping.Pedidos.Infrastructure;
using OnlineShopping.Shared.Events;
using OnlineShopping.Shared.Messaging;
using System.Text.Json;

namespace OnlineShopping.Pedidos.Endpoints
{
    public static class PedidoEndpoints
    {
        public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("/pedidos", async (Guid clienteId, decimal valorTotal, EventStoreDbContext db, RabbitMqService rabbit) =>
            {
                var pedidoId = Guid.NewGuid();
                var evento = new PedidoCriado(pedidoId, clienteId, valorTotal);

                // Salva evento no banco
                var record = new EventRecord
                {
                    Id = Guid.NewGuid(),
                    AggregateId = pedidoId,
                    Type = nameof(PedidoCriado),
                    Data = JsonSerializer.Serialize(evento),
                    CreatedAt = DateTime.UtcNow
                };

                db.Events.Add(record);
                await db.SaveChangesAsync();

                // Publica no RabbitMQ
                rabbit.Publish(evento);

                return Results.Ok(new { PedidoId = pedidoId, Status = "Criado" });
            });

            app.MapGet("/pedidos/{id}", async (Guid id, EventStoreDbContext db) =>
            {
                var eventos = await db.Events
                    .Where(e => e.AggregateId == id)
                    .OrderBy(e => e.CreatedAt)
                    .ToListAsync();

                return eventos.Count == 0 ? Results.NotFound() : Results.Ok(eventos);
            });
        }
    }
}
