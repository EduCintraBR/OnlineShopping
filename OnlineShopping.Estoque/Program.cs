using OnlineShopping.Shared.Events;
using OnlineShopping.Shared.Messaging;

var rabbitPedidos = new RabbitMqService("pedidos");
var rabbitEstoque = new RabbitMqService("estoque");

rabbitPedidos.Subscribe<PedidoCriado>(pedido =>
{
    Console.WriteLine($"[Estoque] Recebido Pedido {pedido.PedidoId}");

    // Simulação: sempre reserva
    var evento = new EstoqueReservado(pedido.PedidoId);
    rabbitEstoque.Publish(evento);

    Console.WriteLine($"[Estoque] Reservado para Pedido {pedido.PedidoId}");
});

Console.WriteLine("Estoque aguardando eventos...");
Console.ReadLine();
