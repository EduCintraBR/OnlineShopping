using OnlineShopping.Shared.Events;
using OnlineShopping.Shared.Messaging;

var rabbitEstoque = new RabbitMqService("estoque");
var rabbitPagamentos = new RabbitMqService("pagamentos");

rabbitEstoque.Subscribe<EstoqueReservado>(evento =>
{
    Console.WriteLine($"[Pagamentos] Processando Pedido {evento.PedidoId}");

    // Simulação: sempre aprova
    var pagamento = new PagamentoAprovado(evento.PedidoId);
    rabbitPagamentos.Publish(pagamento);

    Console.WriteLine($"[Pagamentos] Aprovado Pedido {evento.PedidoId}");
});

Console.WriteLine("Pagamentos aguardando eventos...");
Console.ReadLine();
