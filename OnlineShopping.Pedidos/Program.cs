using OnlineShopping.Shared.Events;
using OnlineShopping.Shared.Messaging;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var rabbit = new RabbitMqService("pedidos");

var eventStore = new List<object>();

app.MapPost("/pedidos", (Guid clienteId, decimal valorTotal) =>
{
    var pedidoId = Guid.NewGuid();
    var evento = new PedidoCriado(pedidoId, clienteId, valorTotal);

    // Salva evento
    eventStore.Add(evento);

    // Publica no RabbitMQ
    rabbit.Publish(evento);

    return Results.Ok(new { PedidoId = pedidoId, Status = "Criado" });
});

app.MapGet("/pedidos/{id}", (Guid id) =>
{
    var eventos = eventStore.Where(e =>
        (e as PedidoCriado)?.PedidoId == id ||
        (e as EstoqueReservado)?.PedidoId == id ||
        (e as PagamentoAprovado)?.PedidoId == id
    ).ToList();

    return eventos.Count == 0 ? Results.NotFound() : Results.Ok(eventos);
});

app.Run();
